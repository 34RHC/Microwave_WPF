using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microondas_WPF.MVVM
{
    public class MicrowaveModel
    {
        public bool IsDoorOpen { get; set; }
        public MicrowaveState State { get; set; }
        public int CookingTime { get; set; }
        public int PowerLevel { get; set; }
    }
}
