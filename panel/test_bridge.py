"""Offline integration test. Requires lupa, never starts the game."""
import os
import tempfile
import sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base/'testlib'))
from lupa.lua54 import LuaRuntime

def check(top):
    lua=LuaRuntime()
    lua.globals().top=top
    lua.execute("""
function LoopInGameThreadWithDelay(ms,fn) step=fn end
function object(t)
    t.IsValid=function() return true end
    return t
end
function drink(name)
    local owner=object{GetFullName=function() return name end}
    return object{
        GetOwner=function() return owner end,AlcoholMax=25,AlcoholCurrent=0,TotalTP=2,
        SetCurrentAlcohol=function(s,v,b) assert(b==true); s.AlcoholCurrent=v end,
        SetTotalTP=function(s,v) s.TotalTP=v end,
        SetAlcoholMax=function(s,v) s.AlcoholMax=v end
    }
end
player=drink('BP_Drinker_Player_C')
fam=drink('BCS_Drinker_Bartender')
function FindAllOf(s) if board then return {fam,player} end end
lib=object{GetMaxSkillRank=function() return top end}
function StaticFindObject(s) assert(s=="/Script/Bacchus.Default__BCS_SkillDataFunctionLibrary");return lib end
p=object{CurrentMaxLP=3,BaseHandLimit=2,InitialActiveTrickCount=0,CurrentSoulCapacity=4,CurrentSoulVariety=7,
    coins=0,level=1,lp=1,ranks={},GetPlayerLevel=function(s) return s.level end,
    SetPlayerLevel=function(s,v) s.level=v end,GetCoin=function(s) return s.coins end,
    SetCoin=function(s,v) s.coins=math.min(9999,v) end,GetLP=function(s) return s.lp end,
    SetLP=function(s,v) s.lp=v end,GetSkillRank=function(s,i) return s.ranks[i] or top-3 end,
    SetSkillRank=function(s,i,v) s.ranks[i]=v end,IsLoading=function() return loading end}
main=object{ClearAllSkillItemSeals=function() unsealed=true end}
function FindFirstOf(s) if s=="BCS_PlayerProgressSubsystem" then return p else return main end end
""")
    lua.execute((base/"main.lua").read_text(),name="@Scripts/main.lua")
    def run(n=1):
        for _ in range(n):lua.globals().step()
        out=dict(line.split('=') for line in (folder/'live.txt').read_text().splitlines())
        assert out.get('phase')!='error',out
        return out
    def queue(id,changes):
        (folder/'request.txt').write_text(str(id)+'\n'+''.join(f'{k}={v},{int(k=="max")}\n' for k,v in changes.items()))
    changes=dict(level=20,max=999,now=37,coin=9000,maxlp=9,lp=8,tp=30,hand=7,startcards=2,soul=7,variety=13,fammax=16,famnow=15,famtp=4)
    changes.update({f'card{i}':1+i%4 for i in range(1,11)})
    queue(1,changes)
    assert run()['phase']=='menu'
    lua.execute("board=true;loading=true")
    assert run(6)['phase']=='loading'
    lua.execute('loading=false')
    out=run(5)
    for k,v in changes.items():
        assert out[k]==str(v) and out['ack'+k]=='1',(k,v,out)
    assert not (folder/'request.txt').exists()
    lua.execute('player.AlcoholMax=18;player.AlcoholCurrent=24')
    out=run()
    assert out['max']=='999' and out['now']=='24' and out['locked']=='1'
    queue(2,{'unseal':1})
    assert run()['locked']=='1' and lua.globals().unsealed
    queue(3,{})
    lua.execute('player.AlcoholMax=27')
    assert run()['max']=='27'
    queue(4,dict(coin=15000,level=999))
    out=run()
    assert out['ackcoin']=='-1' and out['acklevel']=='-1' and out['level']=='20'
    print("PASS 24 values, queued load, card scale",top,"lock, action, stop and rejection")
prev=os.getcwd()
with tempfile.TemporaryDirectory(dir=base) as temp:
    try:
        os.chdir(temp)
        folder=Path('ue4ss/Mods/BacchusPanel')
        (folder/'Scripts').mkdir(parents=True)
        (folder/'Scripts/main.lua').touch()
        for rank in [3,4]:check(rank)
    finally:os.chdir(prev)
