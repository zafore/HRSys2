
using HRSys.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


namespace HRSys.BLL
{
    public class MachinesModel
    {
        public Machine Machine { get; set;}
        public List<Machine> MachineList { get; set; }
    }
    public class NastedBranch
    {
        public int Branch_Id { get; set; }
        public string Branch_Name { get; set; }
        public string Governorate_Name { get; set; }
        public string Area_Name { get; set; }
        public List<Branchdata> BranchList { get; set; }
        public List<DepartmentData> DeparmentList { get; set; }

    }
    public class Branchdata
    {
        public int Branch_Id { get; set; }
        public string Branch_Name { get; set; }

    }
    public class DepartmentData
    {
        public int Department_Id { get; set; }
        public string Department_Name { get; set; }
        public List<Section> SectionList { get; set; }

    }
    public class NastedDepartment
    {
        public int Branch_Id { get; set; }
        public string Branch_Name { get; set; }
        public int Department_Id { get; set; }
        public string Department_Name { get; set; }
        public List<SectionData> SectionList { get; set; }

    }

    public class SectionData
    {
        public int Department_Id { get; set; }
        public int  Section_Id { get; set; }
        public string Section_Name { get; set; }

    }



}