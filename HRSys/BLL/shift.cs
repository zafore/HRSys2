using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRSys.BLL
{
    public class shift
    {
        public class PostShift_Details
        {
            public int Shift_D_Id { get; set; }
            public int Shift_Id { get; set; }
            public int DayID { get; set; }
            public int Shift_hours { get; set; }
            public bool Shift_Parts { get; set; }
            
            public DateTime? Start_Shift_Time { get; set; }
            public DateTime? End_Shift_Time { get; set; }
        
            public DateTime? Start_Shift_Time2 { get; set; }
            public DateTime? End_Shift_Time2 { get; set; }
            public bool Shift_D_In_Use { get; set; }
            public bool Day_Off { get; set; }
            public bool Morning_Delay { get; set; }


        }
    }
}