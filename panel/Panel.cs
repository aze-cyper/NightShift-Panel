using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Windows.Input;
using System.Threading;
using System.Text;
using System.Globalization;
using System.Windows.Shapes;
using Path=System.IO.Path;

class PanelWindow:Window{
 static Brush Gradient(string a,string b,double angle=0){
    return new LinearGradientBrush((Color)ColorConverter.ConvertFromString(a),(Color)ColorConverter.ConvertFromString(b),angle);
 }
 static FrameworkElement Glyph(string code,double size,string color){
    if(code=="\uE8A5"||code=="\uE916"){
        string curves=code=="\uE8A5"?"M 3,2 L 13,2 13,16 3,16 Z M 6,2 L 15,0 18,13 13,14 M 8,6 L 10,9 8,12 6,9 Z":"M 1,2 L 17,2 9,10 1,2 M 9,10 L 9,16 M 5,16 L 13,16 M 5,6 L 13,6 M 11,6 L 15,0";
        return new System.Windows.Shapes.Path{Data=Geometry.Parse(curves),Stroke=B(color),StrokeThickness=1.45,StrokeLineJoin=PenLineJoin.Round,Stretch=Stretch.Uniform,Width=size,Height=size,VerticalAlignment=VerticalAlignment.Center};
    }
    var t=T(code,size,color);t.FontFamily=new FontFamily("Segoe MDL2 Assets");return t;
 }
 static Border Frame(string a,string b,string stroke){
    var f=Box(a,16);f.Background=Gradient(a,b,38);f.BorderThickness=new Thickness(1);f.BorderBrush=B(stroke);return f;
 }
 static Button Preset(string text,string note,string icon,string accent,Action action){
    Button b=Btn("",action,"#322938");
    var p=new Canvas{Width=242,Height=45};
    Put(p,Glyph(icon,17,accent),13,14);
    Put(p,T(text,14,light,true),41,12);var t=T(note,12,accent,true);
    t.TextAlignment=TextAlignment.Right;Put(p,t,125,14,101);b.Content=p;return b;
 }
 static void NameControl(DependencyObject o,string name){
    System.Windows.Automation.AutomationProperties.SetName(o,name);
 }

 const string bg="#100F16",card="#211D29",edge="#383040",light="#F4F3EF",muted="#BCB1C2",gold="#FFCF8C",mint="#81DEC8",rose="#FF908E",dark="#16131D";
 static Brush B(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
 static TextBlock T(string s,double size=14,string color=light,bool bold=false){
    return new TextBlock{Text=s,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center};
 }
 static StackPanel Stack(bool row=false){return new StackPanel{Orientation=row?Orientation.Horizontal:Orientation.Vertical};}
 static Border Box(string color,int r=10){return new Border{Background=B(color),CornerRadius=new CornerRadius(r)};}
 static void Put(Canvas c,FrameworkElement e,double x,double y,double w=0,double h=0){
   c.Children.Add(e);Canvas.SetLeft(e,x);Canvas.SetTop(e,y);if(w>0)e.Width=w;if(h>0)e.Height=h;
 }
 static ControlTemplate buttons=(ControlTemplate)XamlReader.Parse(
 @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>
 <Border Name='face' CornerRadius='7' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'>
 <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>
 <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='face' Property='Opacity' Value='0.76'/><Setter TargetName='face' Property='BorderBrush' Value='#FFCF8C'/></Trigger>
 <Trigger Property='IsPressed' Value='True'><Setter TargetName='face' Property='Opacity' Value='0.55'/></Trigger>
 <Trigger Property='IsEnabled' Value='False'><Setter TargetName='face' Property='Opacity' Value='0.45'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
 static Button Btn(string text,Action run,string color=edge,string ink=light,double size=14){
    var b=new Button{Content=text,Template=buttons,Background=B(color),Foreground=B(ink),BorderBrush=B(color),BorderThickness=new Thickness(1),Cursor=Cursors.Hand,FontSize=size,FontWeight=FontWeights.SemiBold};
    b.Padding=new Thickness(3);b.Click+=delegate{run();};return b;
 }
 static ControlTemplate checkbox=(ControlTemplate)XamlReader.Parse(
 @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='CheckBox'>
 <StackPanel Orientation='Horizontal' VerticalAlignment='Center'>
 <Border Name='square' Width='17' Height='17' BorderBrush='#85768C' BorderThickness='1.4' CornerRadius='4' Background='#16131D'>
 <Path Name='tick' Data='M 2,7 L 6,11 L 12,3' Stroke='#100F16' StrokeThickness='2' Visibility='Hidden'/>
 </Border><ContentPresenter Margin='4,0,0,0' VerticalAlignment='Center'/></StackPanel>
 <ControlTemplate.Triggers>
 <Trigger Property='IsChecked' Value='True'><Setter TargetName='square' Property='Background' Value='#FFCF8C'/><Setter TargetName='square' Property='BorderBrush' Value='#FFCF8C'/><Setter TargetName='tick' Property='Visibility' Value='Visible'/></Trigger>
 <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='square' Property='BorderBrush' Value='#FFCF8C'/></Trigger>
 <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='square' Property='BorderBrush' Value='#81DEC8'/></Trigger>
 </ControlTemplate.Triggers></ControlTemplate>");
 static CheckBox Check(string caption){
    return new CheckBox{Content=caption,Template=checkbox,VerticalContentAlignment=VerticalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Cursor=Cursors.Hand,FontSize=13,Foreground=B(muted)};
 }
 class Item{
    public string k,label;public int min,max,init;public TextBox input;public TextBlock actual;
    public CheckBox use,hold;public bool selected{get{return use.IsChecked==true;}}
    public void Select(int v,bool freeze=false){input.Text=v.ToString();use.IsChecked=true;hold.IsChecked=freeze;}
    public int Value(){
        int v;
        if(!int.TryParse(input.Text,out v)||v<min||v>max)throw new Exception(label+" 允许的范围为 "+min+" – "+max);
        return v;
    }
 }
 readonly Dictionary<string,Item> items=new Dictionary<string,Item>();
 readonly List<Button> tabs=new List<Button>();
 readonly List<Canvas> pages=new List<Canvas>();
 readonly Link link;
 readonly string profile;
 readonly Canvas surface=new Canvas{Width=1000,Height=718,Background=B(bg)};
 readonly TextBlock phase=T("",13,mint,true), msg=T("",13,muted), count=T("",13,gold), reading=T("— / —",28,light,true), extras=T("",13,muted),sub=T("",12,muted);
 readonly Border bar=Box(mint,3);
 readonly Button boot,apply,toggle;
 readonly DispatcherTimer timer=new DispatcherTimer();
 readonly string[] titles={"玩家属性","酒诡卡","对手与辅助"};
 readonly string[] cards={"查验","双杯双饮","冷静","恶魔的祝福","错乱之钟","碎杯破局","兴奋剂","天堂地狱","呕吐之吻","重置一饮"};
 Dictionary<string,string> last;
 string sent;string[] waiting=new string[0];bool silent,preview;
 int page;
 public PanelWindow(string folder,bool render=false){
    link=new Link(folder);profile=Path.Combine(link.src,"profile.txt");preview=render;
    Title="夜场   /   NightShift    ·    酒鬼女神的酒诡";Background=B(bg);FontFamily=new FontFamily("Microsoft YaHei UI");
    WindowStartupLocation=WindowStartupLocation.CenterScreen;ResizeMode=ResizeMode.CanResize;
    Width=Math.Min(1016,SystemParameters.WorkArea.Width);Height=Math.Min(757,SystemParameters.WorkArea.Height);
    MinWidth=740;MinHeight=540;UseLayoutRounding=true;Content=new Viewbox{Child=surface};
    var bmp=new BitmapImage();bmp.BeginInit();bmp.CacheOption=BitmapCacheOption.OnLoad;
    using(var stream=typeof(PanelWindow).Assembly.GetManifestResourceStream("NightShift.png")){
         bmp.StreamSource=stream;bmp.EndInit();
    }
    Icon=bmp;
    surface.Background=Gradient("#211521","#110F17",58);
    var brand=new Image{Source=bmp};RenderOptions.SetBitmapScalingMode(brand,BitmapScalingMode.HighQuality);
    Put(surface,brand,18,11,68,68);
    Put(surface,T("夜场",25,light,true),97,13);
    var word=T("N I G H T S H I F T",12,gold,true);word.FontFamily=new FontFamily("Segoe UI Semibold");
    Put(surface,word,163,24);
    Put(surface,T("酒鬼女神的酒诡    /    单机调节面板",13,muted),99,50);
    var led=Box(card,18);led.Child=phase;phase.HorizontalAlignment=HorizontalAlignment.Center;
    Put(surface,led,565,27,166,34);
    var pin=Check(" 置顶");pin.Click+=delegate{Topmost=pin.IsChecked==true;};Put(surface,pin,751,32,76,26);
    toggle=Btn("启用联动",()=>Safe(Toggle),edge,light,13);Put(surface,toggle,838,25,136,38);
    Put(surface,Frame("#26202C","#1D1B25","#413443"),24,91,655,514);
    for(int i=0;i<3;i++){
        int j=i;var t=Btn(titles[i],()=>Switch(j),dark,muted,15);var line=Stack(true);var symbol=Glyph(new[]{"\uE77B","\uE8A5","\uE90F"}[i],15,muted);
        symbol.Margin=new Thickness(0,0,9,0);line.Children.Add(symbol);line.Children.Add(new TextBlock{Text=titles[i]});
        t.Content=line;NameControl(t,titles[i]);tabs.Add(t);Put(surface,t,42+158*i,108,149,38);
        var p=new Canvas();pages.Add(p);Put(surface,p,42,158,620,435);
    }
    Put(surface,count,532,118,125);
    var a=pages[0]; Header(a);
    Row(a,0,"level","玩家等级",1,20,20);
    Row(a,1,"coin","金币",0,999999,9999);
    Row(a,2,"max","醉酒上限",1,9999,999);
    Row(a,3,"now","当前醉酒度",0,9999,0);
    Row(a,4,"tp","TP",0,9999,99);
    Row(a,5,"maxlp","蜡烛上限",1,99,9);
    Row(a,6,"lp","剩余蜡烛",0,99,9);
    Row(a,7,"hand","手牌上限",2,7,7);
    Row(a,8,"startcards","起手酒诡卡",0,2,2);
    Row(a,9,"soul","灵魂容量",3,7,7);
    var c=pages[1];Header(c,true);
    for(int i=0;i<10;i++)Row(c,i,"card"+(i+1),cards[i],1,4,4);
    var o=pages[2];Header(o);
    Row(o,0,"fammax","对手醉酒上限",1,9999,10);
    Row(o,1,"famnow","对手醉酒度",0,9999,9);
    Row(o,2,"famtp","对手 TP",0,9999,0);
    Row(o,3,"variety","玩家灵魂种类",7,13,13);
    Put(o,T("牌桌操作",16,light,true),4,212);
    Put(o,T("进入对局后直接执行一次，保留已提交的锁定项。",13,muted),4,245);
    string[] actions={"unseal","flip","reset"},labels={"解除封印","翻回手牌","清空梵诡槽"};
    for(int i=0;i<3;i++){
        int j=i;Put(o,Btn(labels[i],()=>Safe(()=>Submit(false,actions[j]))),4+206*i,280,196,43);
    }
    var hint=T("上限过低可能导致立刻落败。修改等级、金币或卡牌后，游戏可能自动保存进度。停用联动不会回退存档。",13,muted);
    hint.TextWrapping=TextWrapping.Wrap;hint.LineHeight=24;Put(o,hint,4,353,596);
    Put(surface,Frame("#512034","#271D2A","#6C3548"),696,91,280,201);
    var bubbles=new Canvas{Width=277,Height=196,ClipToBounds=true,IsHitTestVisible=false};
    Put(surface,bubbles,697,92);
    foreach(int diam in new[]{77,101,129,164}){
        var ring=new Ellipse{Stroke=B("#975061"),Opacity=.34,StrokeThickness=1};
        Put(bubbles,ring,222-diam*.5,59-diam*.5,diam,diam);
    }
    var glass=new System.Windows.Shapes.Path{Data=Geometry.Parse("M 0,0 L 46,0 L 23,25 Z M 23,25 L 23,42 M 12,43 L 34,43 M 10,10 Q 14,7 22,10 T 37,10 M 28,14 L 44,-9"),Stroke=B(gold),StrokeThickness=2.3,StrokeLineJoin=PenLineJoin.Round,Opacity=.87};
    Put(bubbles,glass,199,40);Put(bubbles,new Ellipse{Fill=B("#FF787A")},228,37,11,11);
    Put(surface,T("本局醉酒度",14,"#F9DFCE",true),716,109);
    Put(surface,reading,716,136,181);
    Put(surface,Box("#633848",4),716,186,240,6);Put(surface,bar,716,186,0,6);bar.Background=Gradient("#FB6874",gold);bar.Width=0;
    Put(surface,extras,716,208,245);Put(surface,sub,716,240,248);
    Put(surface,Frame("#292130","#1F1B27","#433447"),696,307,280,298);
    Put(surface,T("快捷配置",17,light,true),716,323);
    Put(surface,T("可叠加，应用后生效",12,muted),716,350);
    Put(surface,Preset("千杯不醉","上限 999","\uE916",gold,()=>{items["max"].Select(999,true);items["now"].Select(0);Switch(0);}),714,379,244,44);
    Put(surface,Preset("全卡满阶","全部 4 阶","\uE8A5","#FFA5AE",()=>{for(int i=1;i<=10;i++)items["card"+i].Select(4);Switch(1);}),714,431,244,44);
    Put(surface,Preset("满级开局","等级与资源","\uE734",mint,()=>{items["level"].Select(20);items["coin"].Select(9999);items["maxlp"].Select(9);items["lp"].Select(9);items["hand"].Select(7);Switch(0);}),714,483,244,44);
    Put(surface,Btn("存为预设",()=>Safe(Save)),716,541,115,40);
    Put(surface,Btn("读取预设",()=>Safe(LoadPreset)),841,541,115,40);
    Put(surface,Btn("清空选择",Clear),24,625,104,44);
    Put(surface,Btn("停止锁定",()=>Safe(()=>Stop())),138,625,106,44);
    Put(surface,Btn("使用说明",Help),254,625,105,44);
    Put(surface,Btn("读取当前值",CopyCurrent),369,625,126,44);
    apply=Btn("应用设置",()=>Safe(()=>Submit(false)),edge,mint,15);Put(surface,apply,588,625,155,44);
    boot=Btn("应用并启动游戏   ›",()=>Safe(()=>Submit(true)),gold,dark,15);boot.Background=Gradient("#FFDC9D","#FFAE81");Put(surface,boot,755,625,221,44);
    Put(surface,msg,26,684,948,21);msg.TextTrimming=TextTrimming.CharacterEllipsis;
    Switch(0);Refresh();Tell("只提交勾选项。启动前可排队，进入牌桌后执行。等级和资源可能随游戏自动存档。");
    timer.Interval=TimeSpan.FromMilliseconds(800);timer.Tick+=delegate{Refresh();};if(!render)timer.Start();
 }
 void Header(Canvas p,bool ranks=false){
    Put(p,T("修改    项目",12,muted),4,5);if(!ranks)Put(p,T("范围",12,muted),195,5);
    Put(p,T("实测值",12,muted),ranks?200:292,5);Put(p,T(ranks?"选择卡牌等级":"目标值",12,muted),ranks?365:434,5);Put(p,T("锁定",12,muted),571,5);
 }
 void Row(Canvas p,int i,string k,string label,int lo,int hi,int init){
    int y=i*40+31;
    var f=new Item{k=k,label=label,min=lo,max=hi,init=init,use=Check(""),hold=Check(""),actual=T("—",14,mint,true)};
    items[k]=f;
    Put(p,Box(edge,0),3,y-2,610,1);Put(p,f.use,8,y+7,25,23);
    var title=T(label,14);title.Cursor=Cursors.Hand;title.MouseLeftButtonDown+=delegate{f.use.IsChecked=!f.selected;};Put(p,title,43,y+8);
    bool ranks=k.StartsWith("card");if(!ranks)Put(p,T(lo+" – "+hi,12,muted),194,y+9);
    Put(p,f.actual,ranks?204:293,y+8,76);
    var box=Box(dark,6);if(!ranks)Put(p,box,374,y+2,161,32);
    f.input=new TextBox{Text=init.ToString(),TextAlignment=TextAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,BorderThickness=new Thickness(0),Background=B(dark),Foreground=B(light),CaretBrush=B(gold),FontSize=15,MaxLength=6};
    NameControl(f.input,label+"目标值");NameControl(f.use,"修改"+label);NameControl(f.hold,"锁定"+label);
    if(!ranks)Put(p,f.input,410,y+3,89,30);
    f.input.GotKeyboardFocus+=delegate{f.input.SelectAll();};f.input.TextChanged+=delegate{if(!silent)f.use.IsChecked=true;};
    Action<int> step=delta=>{int v;if(!int.TryParse(f.input.Text,out v))v=f.init;f.input.Text=Math.Max(lo,Math.Min(hi,v+delta)).ToString();f.use.IsChecked=true;};
    if(ranks){
        var levels=new List<Button>();
        Action render=()=>{for(int n=0;n<levels.Count;n++){
            bool active=f.selected&&f.input.Text==(n+1).ToString();
            levels[n].Background=levels[n].BorderBrush=B(active?gold:dark);
            levels[n].Foreground=B(active?dark:muted);
        }};
        for(int n=1;n<=4;n++){
            int rank=n;var btn=Btn(n+" 阶",()=>f.Select(rank,f.hold.IsChecked==true),dark,muted,13);
            NameControl(btn,label+" "+n+"阶");levels.Add(btn);Put(p,btn,276+66*(n-1),y+3,60,31);
        }
        f.input.TextChanged+=delegate{render();};f.use.Checked+=delegate{render();};f.use.Unchecked+=delegate{render();};
    }else{
        var less=Btn("−",()=>step(-1),edge,light,17);var more=Btn("+",()=>step(1),edge,light,17);
        NameControl(less,"减少"+label);NameControl(more,"增加"+label);
        Put(p,less,374,y+2,32,32);Put(p,more,503,y+2,32,32);
    }
    Put(p,f.hold,576,y+8,26,22);f.hold.ToolTip="每 0.45 秒比较实测值，有变化时重新应用";
    f.use.Checked+=delegate{title.Foreground=B(gold);UpdateCount();};
    f.use.Unchecked+=delegate{title.Foreground=B(light);f.hold.IsChecked=false;UpdateCount();};
    f.hold.Checked+=delegate{f.use.IsChecked=true;};
 }
 void UpdateCount(){count.Text="已选择   "+items.Values.Count(f=>f.selected)+"  项";}
 void Switch(int j){
    page=j;for(int i=0;i<tabs.Count;i++){
        tabs[i].Background=tabs[i].BorderBrush=B(i==j?"#553344":dark);
        tabs[i].Foreground=B(i==j?gold:muted);var symbol=((StackPanel)tabs[i].Content).Children[0];if(symbol is TextBlock)((TextBlock)symbol).Foreground=tabs[i].Foreground;else ((Shape)symbol).Stroke=tabs[i].Foreground;pages[i].Visibility=i==j?Visibility.Visible:Visibility.Collapsed;
    }UpdateCount();
 }
 void Safe(Action a){try{a();}catch(Exception e){Tell(e.Message,true);}}
 void Tell(string note,bool bad=false){msg.Text=note;msg.ToolTip=note;msg.Foreground=B(bad?rose:muted);}
 void Clear(){foreach(var f in items.Values)f.use.IsChecked=false;Tell("已清空面板选择。停止已生效的锁定请点“停止锁定”。");}
 void CopyCurrent(){
    if(last==null){Tell("尚无游戏回读数据。",true);return;}
    silent=true;
    foreach(var f in items.Values){int v;if(last.ContainsKey(f.k)&&!f.selected&&int.TryParse(last[f.k],out v)&&v>=f.min&&v<=f.max)f.input.Text=v.ToString();}
    silent=false;Tell("已将当前值填入未勾选的项目，已选项保持不变。");
 }
 string[] Collect(){
    var list=items.Values.Where(f=>f.selected).Select(f=>f.k+"="+f.Value()+","+(f.hold.IsChecked==true?"1":"0")).ToArray();
    foreach(var pair in new[]{"lp:maxlp","now:max","famnow:fammax"}){
        var keys=pair.Split(':');var a=items[keys[0]];var b=items[keys[1]];
        if(a.selected&&b.selected&&a.Value()>b.Value())throw new Exception(a.label+" 不能大于 "+b.label);
    }
    return list;
 }
 void Save(){var fields=Collect();File.WriteAllLines(profile,fields,Encoding.ASCII);Tell("已保存预设，共 "+fields.Length+" 项。");}
 void LoadPreset(){
    if(!File.Exists(profile))throw new Exception("还没有保存过预设。");
    Clear();foreach(var line in File.ReadAllLines(profile)){
        string[] a=line.Split('=',',');int v;
        if(a.Length==3&&items.ContainsKey(a[0])&&int.TryParse(a[1],out v))items[a[0]].Select(v,a[2]=="1");
    }
    Collect();Tell("已载入预设，可继续调整。");
 }

 bool Confirm(string s){return MessageBox.Show(this,s,"夜场 · 本地游戏联动",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;}
 bool Enable(){
    if(link.Enabled)return true;
    if(link.Running)throw new Exception("首次联动需要重启游戏，请先退出游戏。");
    if(!Confirm("将在本游戏 Win64 目录启用 UE4SS 实验版和本地 Lua 模组。它会随游戏加载，可能与当前版本不兼容。\n\n只启用本面板模组。游戏可能自动保存等级、金币和卡牌等进度，停用不会回退存档。是否继续？"))return false;
    link.Install();Refresh();return true;
 }
 void Toggle(){
    if(link.Enabled){link.Disable();sent=null;Tell("已停用联动并取消排队。不会回退已保存的进度。");Refresh();}
    else if(Enable())Tell("联动已启用。可以提交设置或启动游戏。");
 }
 void Submit(bool launch,string action=null){
    string[] fields;
    if(action==null){
        fields=Collect();
        if(fields.Length==0&&!launch)throw new Exception("先勾选要调整的数值。");
    }else{
        if(last==null||last["phase"]!="play")throw new Exception("请先进入牌桌，等待面板连接。");
        fields=new[]{action+"=1,0"};
    }
    if(launch&&link.Running)throw new Exception("游戏正在运行，请使用“应用设置”。");
    if(launch&&!Confirm("将运行此目录下没有数字签名的游戏程序。请仅在信任来源时启动。\n\n是否启动游戏？"))return;
    if(!Enable())return;
    if(fields.Length>0){
        sent=link.Send(fields);waiting=fields.Select(s=>s.Split('=')[0]).ToArray();
        Tell("已提交 "+fields.Length+" 项，等待进入牌桌和游戏回读。");
    }
    if(launch)link.Start();
    Refresh();
 }
 void Stop(){
    if(link.Enabled){
        if(link.Running)link.Send(new string[0]);
        else if(File.Exists(link.request))File.Delete(link.request);
    }
    foreach(var f in items.Values)f.hold.IsChecked=false;
    sent=null;Tell("已撤销排队或请求停止锁定，已经改变的数值不会自动回退。");
 }
 void Help(){
    MessageBox.Show(this,
    "启动前  ·  勾选数值，点“应用并启动游戏”。也可点“应用设置”排队，然后手动启动。进入牌桌后才会执行。\n\n对局中  ·  Alt + Tab 切换，或勾选置顶配合窗口模式。输入目标后点“应用设置”。新提交会替换上一组锁定。只在本次游戏会话中生效，预设需手动读取。\n\n实测值  ·  来自游戏接口。“—”代表暂未读到。锁定每约 0.45 秒检查一次，不能保证拦截结算。已提交的单次项不会自动重复执行。卡牌按 1–4 阶设置，不会自动解锁未获得的牌。\n\n停用  ·  游戏完全退出后点“停用联动”。如果游戏无法进入，请先停用。\n\n游戏可能保存进度，停用不会恢复旧存档。UE4SS 为实验版，本工具尚未完成真机对局验证。",
    "使用说明",MessageBoxButton.OK,MessageBoxImage.Information);
 }
 string Live(string key){return last!=null&&last.ContainsKey(key)?last[key]:"—";}
 void Refresh(){
    bool running=!preview&&link.Running;
    if(!preview)last=running?link.Read():null;
    boot.IsEnabled=!running;toggle.IsEnabled=!running;
    toggle.Content=link.Enabled?"停用联动":"启用联动";
    string mode=Live("phase");
    phase.Text=last==null?(running?"●   等待游戏联动":File.Exists(link.request)?"●   已排队":"○   游戏未运行"):
        mode=="play"?"●   牌桌已连接":mode=="menu"?"●   等待进入牌桌":mode=="loading"?"●   正在读档":"联动脚本异常";
    phase.Foreground=B(mode=="play"?mint:mode=="error"?rose:muted);
    foreach(var f in items.Values){
        f.actual.Text=Live(f.k);
        f.actual.Foreground=B(Live("ack"+f.k)=="-1"?rose:mint);
    }
    reading.Text=Live("now")+" / "+Live("max");
    double v,cap;bar.Width=double.TryParse(Live("now"),out v)&&double.TryParse(Live("max"),out cap)&&cap>0?240*Math.Min(1,Math.Max(0,v/cap)):0;
    extras.Text="等级  "+Live("level")+"       金币  "+Live("coin")+"       LP  "+Live("lp");
    sub.Text="经验  "+Live("xp")+"      梵诡槽  "+Live("gauge")+"      锁定  "+Live("locked");
    if(running&&link.Enabled&&last==null) phase.ToolTip="若进入牌桌后仍未连接，请检查游戏 Win64 目录的 ue4ss/UE4SS.log，并确认版本兼容。";
    else phase.ToolTip=null;
    if(sent!=null&&Live("id")==sent){
        var failed=waiting.Where(k=>Live("ack"+k)=="-1").ToList();
        int ok=waiting.Count(k=>Live("ack"+k)=="1");
        if(mode=="error"){Tell("脚本异常，请查看 Win64 下的 ue4ss/UE4SS.log。",true);return;}
        if(mode!="play"){Tell("联动已连接，等待进入牌桌后执行。");return;}
        var pending=waiting.Where(k=>Live("ack"+k)!="1"&&Live("ack"+k)!="-1").ToList();
        Func<string,string> display=k=>items.ContainsKey(k)?items[k].label:k;
        if(failed.Count>0)Tell("未通过回读或调用失败  ·  "+string.Join("、",failed.Select(display))+"。请核对实测值。",true);
        else if(pending.Count>0)Tell("待游戏提供数据  ·  "+string.Join("、",pending.Select(display)));
        else Tell("已执行 "+ok+" 项。数值请查看实测栏，牌桌操作请在游戏内确认。");
        if(pending.Count==0)sent=null;
    }
 }
 void Screenshot(string path){
    surface.Measure(new Size(1000,718));surface.Arrange(new Rect(0,0,1000,718));surface.UpdateLayout();
    var im=new RenderTargetBitmap(1000,718,96,96,PixelFormats.Pbgra32);im.Render(surface);
    var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(im));using(var f=File.Create(path))png.Save(f);
 }
 void Test(){
    Screenshot(Path.Combine(link.src,"preview.png"));
    if(Collect().Length!=0||items.Count!=24)throw new Exception("defaults");
    for(int i=1;i<=10;i++)items["card"+i].Select(1+(i-1)%4);
    Switch(1);if(Collect().Length!=10)throw new Exception("cards");
    var first=pages[1].Children.OfType<Button>().First(b=>System.Windows.Automation.AutomationProperties.GetName(b)==cards[0]+" 4阶");
    first.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    if(items["card1"].Value()!=4)throw new Exception("rank click");
    items["card1"].Select(1);
    Screenshot(Path.Combine(link.src,"cards.png"));
    Switch(2);Screenshot(Path.Combine(link.src,"extras.png"));
    items["now"].Select(150);items["max"].Select(50);
    bool blocked=false;try{Collect();}catch{blocked=true;}if(!blocked)throw new Exception("limits");
    string dir=Path.Combine(link.src,"check-"+Guid.NewGuid().ToString("N"));
    var test=new Link(dir);test.src=link.src;Directory.CreateDirectory(test.win);
    try{
        test.Setup();test.Send(new[]{"card1=1,0","now=21,1"});test.Send(new[]{"card1=4,0"});
        if(!File.Exists(test.request)||File.ReadAllLines(test.request).Length!=2)throw new Exception("queue");
        File.WriteAllText(test.live,"phase=play\nid=1\nnow=20\nend=1\n");
        if(test.Read()["now"]!="20")throw new Exception("read");
        test.Disable();if(test.Enabled||File.Exists(test.request))throw new Exception("disable");
        test.Setup();if(!test.Enabled)throw new Exception("reenable");
        File.WriteAllText(Path.Combine(link.src,"check.txt"),"OK 24 fields; UI; install/disable/enable; request; telemetry");
    }finally{
        if(Path.GetFullPath(dir).StartsWith(Path.GetFullPath(link.src)+Path.DirectorySeparatorChar+"check-")&&Path.GetFileName(dir).Length==38)Directory.Delete(dir,true);
    }
 }
 [STAThread] public static int Main(string[] args){
    bool test=args.Length>0&&args[0]=="--test";
    string root=AppDomain.CurrentDomain.BaseDirectory;
    try{
        var app=new Application();
        var window=new PanelWindow(root,test);
        if(test){window.Test();return 0;}
        app.Run(window);return 0;
    }catch(Exception e){
        if(test)File.WriteAllText(Path.Combine(root,"panel","check.txt"),e.ToString());
        else MessageBox.Show(e.Message,"面板启动失败");
        return 1;
    }
 }
}
