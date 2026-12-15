-- Bacchus single-player companion. No arbitrary Lua commands in the request file.
local dir = "ue4ss/Mods/BacchusPanel/"
local function exists(p)
    local f = io.open(p.."Scripts/main.lua","rb")
    if f then f:close(); return true end
end
if not exists(dir) then
    local file = debug.getinfo(1,"S").source:gsub("^@",""):gsub("\\","/")
    dir = file:match("^(.*[/])Scripts/main.lua$") or dir
end
local function call(fn,...)
    local ok,v = pcall(fn,...)
    if ok then return v end
end
local function valid(o) return o and call(function() return o:IsValid() end) end
local function getter(o,fn,...)
    if o then return call(function(...) return o[fn](o,...) end,...) end
end
local function prop(o,k) if o then return call(function() return o[k] end) end end
local function sendStatus(t)
    local file = io.open(dir.."live.txt","w")
    if not file then return end
    for k,v in pairs(t) do
        if type(v)=="number" or type(v)=="string" then file:write(k,"=",tostring(v),"\n") end
    end
    file:write("end=1\n")
    file:close()
end
local previous,goals,done,locks,errors = "0",{},{},{},{}
local function readRequest()
    local file=io.open(dir.."request.txt","r")
    if not file then return end
    local stamp=file:read("l")
    if not stamp or not stamp:match("^%d+$") or stamp==previous then file:close();return end
    local nextGoals,nextLocks={},{}
    for s in file:lines() do
        local key,v,lock=s:match("^(%w+)=(%d+),([01])$")
        if key then nextGoals[key]=tonumber(v);nextLocks[key]=lock=="1" end
    end
    file:close()
    -- A request is a single session. Never replay old edits automatically on the next launch.
    if not os.remove(dir.."request.txt") then return end
    if nextGoals.unseal or nextGoals.flip or nextGoals.reset then
        for k,locked in pairs(locks) do
            if locked and not errors[k] then nextGoals[k],nextLocks[k]=goals[k],true end
        end
    end
    previous,goals,locks,done,errors=stamp,nextGoals,nextLocks,{},{}
end
local function findStatus()
    local player,fam
    for _,o in ipairs(call(FindAllOf,"BCS_DrinkerStatusComponent") or {}) do
        if valid(o) then
            local owner=getter(o,"GetOwner")
            if valid(owner) then
                local name=(getter(owner,"GetFullName") or "").." "..(getter(o,"GetFullName") or "")
                local cls=getter(owner,"GetClass")
                for depth=1,6 do
                    if not valid(cls) then break end
                    name=name.." "..(getter(cls,"GetFullName") or "")
                    cls=getter(cls,"GetSuperStruct")
                end
                if name:find("Drinker_Player",1,true) then player=o
                elseif name:find("Drinker_Bartender",1,true) or name:find("Drinker_Fam",1,true) then fam=o end
            end
        end
    end
    return player,fam
end
local player,fam,progress,main
local counter,ready=0,0
local function tick()
    readRequest()
    counter=counter+1
    if not valid(progress) then progress=call(FindFirstOf,"BCS_PlayerProgressSubsystem") end
    if not valid(main) then main=call(FindFirstOf,"BCS_MainGameSubsystem") end
    if not valid(player) or not valid(fam) then
        if counter%4==1 then player,fam=findStatus() end
        if not valid(player) then player=nil end
        if not valid(fam) then fam=nil end
    end
    local state={id=previous,connected=1}
    local p=progress
    if not valid(p) or getter(p,"IsLoading")==true or getter(p,"IsSaving")==true then
        ready=0;state.phase="loading";sendStatus(state);return
    end
    -- Wait for a playable board before consuming player or card changes.
    if player and type(prop(player,"AlcoholMax"))=="number" and prop(player,"AlcoholMax")>0 then
        ready=ready+1
    else ready=0 end
    state.phase=ready>=3 and "play" or "menu"
    local function edit(key,obj,lo,hi,read,write)
        if not obj then return end
        local value=call(read)
        if type(value)~="number" then return end
        state[key]=value
        local v=goals[key]
        if not v or ready<3 or errors[key] or (done[key] and not locks[key]) then return end
        if v<lo or v>hi then errors[key]=1;return end
        if v~=value then
            local ok=pcall(write,v)
            state[key]=call(read)
            if not ok or state[key]~=v then errors[key]=1;return end
        end
        done[key]=true
    end
    local function parameter(key,get,set,lo,hi)
        edit(key,p,lo,hi,function() return getter(p,get) end,function(v) p[set](p,v) end)
    end
    local function field(key,k,lo,hi)
        edit(key,p,lo,hi,function() return p[k] end,function(v) p[k]=v end)
    end
    parameter("level","GetPlayerLevel","SetPlayerLevel",1,20)
    parameter("coin","GetCoin","SetCoin",0,999999)
    field("maxlp","CurrentMaxLP",1,99)
    parameter("lp","GetLP","SetLP",0,99)
    field("hand","BaseHandLimit",2,7)
    field("startcards","InitialActiveTrickCount",0,2)
    field("soul","CurrentSoulCapacity",3,7)
    field("variety","CurrentSoulVariety",7,13)
    state.xp=getter(p,"GetTotalXP")
    state.round=getter(p,"GetCurrentRoundIndex")
    -- GetMaxSkillRank reports the last rank of this build. Translate the UI's 1..4.
    local lib=call(StaticFindObject,"/Script/Bacchus.Default__BCS_SkillDataFunctionLibrary")
    local top=valid(lib) and getter(lib,"GetMaxSkillRank") or nil
    local shift=top==3 and 1 or 0
    state.rankTop=top
    for i=1,10 do
        local k="card"..i
        edit(k,p,1,4,function()
            local r=getter(p,"GetSkillRank",i)
            if type(r)=="number" then return r+shift end
        end,function(v)
            if top~=3 and top~=4 then error("unknown rank scale") end
            p:SetSkillRank(i,v-shift)
        end)
    end
    local function drink(o,prefix)
        edit(prefix.."max",o,1,9999,function() return o.AlcoholMax end,function(v) o:SetAlcoholMax(v) end)
        edit(prefix.."now",o,0,9999,function() return o.AlcoholCurrent end,function(v) o:SetCurrentAlcohol(v,true) end)
        edit(prefix.."tp",o,0,9999,function() return o.TotalTP end,function(v) o:SetTotalTP(v) end)
    end
    drink(player,"");drink(fam,"fam")
    local active=0
    for k,on in pairs(locks) do
        if on and done[k] and not errors[k] then active=active+1 end
    end
    state.locked=active
    if valid(main) then
        state.gauge=getter(main,"GetFamRuleGauge")
        for k,fn in pairs({unseal="ClearAllSkillItemSeals",flip="ClearAllSkillItemFaceDown",reset="ResetFamRuleGauge"}) do
            if goals[k]==1 and ready>=3 and not done[k] and not errors[k] then
                if pcall(function() main[fn](main) end) then done[k]=true else errors[k]=1 end
            end
        end
    end
    for k in pairs(goals) do
        state["ack"..k]=errors[k] and -1 or (done[k] and 1 or 0)
    end
    sendStatus(state)
end
local function update()
    local ok,why=pcall(tick)
    if not ok then
        print("[BacchusPanel] "..tostring(why).."\n")
        sendStatus({phase="error",id=previous})
    end
end
if LoopInGameThreadWithDelay then
    LoopInGameThreadWithDelay(450,update)
else
    LoopAsync(450,function() ExecuteInGameThread(update);return false end)
end
