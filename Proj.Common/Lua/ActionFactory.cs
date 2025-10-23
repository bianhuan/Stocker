using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj.Common.Lua
{
    // 假设这是你通用类库中的某个类
    public class ActionFactory
    {
        public void ExecuteAction(string actionIdentifier)
        {
            // 根据 actionIdentifier 来决定哪个方法被调用
            // 比如 “Greet:Alice” 或 “Compute:42”
            if (actionIdentifier.StartsWith("Greet:"))
            {
                string name = actionIdentifier.Substring("Greet:".Length);
                Greet(name);
            }
            else if (actionIdentifier.StartsWith("Compute:"))
            {
                string numStr = actionIdentifier.Substring("Compute:".Length);
                if (int.TryParse(numStr, out int result))
                {
                    Compute(result);
                }
                else
                {
                    Console.WriteLine("Compute action: invalid number");
                }
            }
            else
            {
                Console.WriteLine("Unknown action: " + actionIdentifier);
            }
        }

        private void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        private void Compute(int value)
        {
            Console.WriteLine($"Computed value is {value}");
        }
    }
}
