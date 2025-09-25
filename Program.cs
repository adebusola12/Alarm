using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


     class Alarm
    {
        public event Action AlarmRang;
        public void Ring()
        
        {
            Console.WriteLine("Alarm is Ringing!!");
            AlarmRang?.Invoke();
        }
    }


class program
{
    static void Main()
    {
        Alarm myAlarm = new Alarm();
        myAlarm.AlarmRang += OnAlarmRang;
        myAlarm.Ring();
    }

    static void OnAlarmRang()
    {
        Console.WriteLine("Wake Up!!");

    }
}
