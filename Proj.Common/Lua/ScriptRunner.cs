using MoonSharp.Interpreter;
using Proj.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Common.Lua
{
    public class ScriptRunner
    {
        private Script? _Script = null;
        private static ScriptRunner? instance=null;
        public static ScriptRunner Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ScriptRunner();
                }
                return instance;
            }
        }
        private ScriptRunner() 
        {
            // 注册 MoonSharp 类型转换等
            // 在多线程或多个脚本环境中可能需要做 Script.DefaultOptions 配置
            _Script = new Script();
            _Script.Options.TailCallOptimizationThreshold = 0; // 禁用尾调用优化以避免某些问题
            _Script.Options.DebugPrint = s => Console.WriteLine(s); // 重定向 print 输出到控制台
            _Script.Globals["print"] = (Action<DynValue>)(v => Console.WriteLine(v.ToPrintString())); // 重定向 print 函数
            _Script.Options.UseLuaErrorLocations = true; // 启用 Lua 错误位置
            _Script.Options.CheckThreadAccess = true; // 启用线程访问检查
            _Script.Options.ScriptLoader = new MoonSharp.Interpreter.Loaders.FileSystemScriptLoader(); // 使用文件系统加载器
            
        }

        public void RunScript(string scriptPath="Lua/Common.lua",params string[] pars)
        {
            // 加载 Lua 脚本文件
            string luaScript = System.IO.File.ReadAllText(scriptPath);
            _Script.DoString(luaScript);


            // 获取 Lua 中 decideAction 函数
            DynValue luaFunc = _Script.Globals.Get("decideAction");
            if (luaFunc.Type != DataType.Function)
            {
                Console.WriteLine("Lua script does not contain decideAction function");
                return;
            }

            var factory = new ActionFactory();

            // 例子1：调用 Greet
            // 不定数量参数
            DynValue result = _Script.Call(luaFunc, DynValue.NewString(pars[0]),DynValue.NewString(pars[0]),DynValue.NewString(pars[0]));
            string actionIdentifier = result.String;
            Logger.Instance.Info($"Lua调用结果: {actionIdentifier}");
            //factory.ExecuteAction(actionIdentifier);

            //// 例子2：调用 Compute
            //{
            //    DynValue result = _Script.Call(luaFunc, DynValue.NewString("Compute"), DynValue.NewNumber(20), DynValue.NewNumber(22));
            //    string actionIdentifier = result.String;
            //    factory.ExecuteAction(actionIdentifier);
            //}

            //// 例子3：未知操作
            //{
            //    DynValue result = _Script.Call(luaFunc, DynValue.NewString("Foo"), DynValue.NewString("Bar"));
            //    string actionIdentifier = result.String;
            //    factory.ExecuteAction(actionIdentifier);
            //}
            // Implementation to run Lua script
            // This is a placeholder for actual Lua script execution logic
            Console.WriteLine($"Running Lua script at: {scriptPath}");
        }
    }
}
