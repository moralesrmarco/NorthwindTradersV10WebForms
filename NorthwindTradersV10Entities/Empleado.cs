using System;
using System.Collections.Generic;

namespace NorthwindTradersV10Entities
{
    public class Empleado
    {
        public int EmployeeID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Title { get; set; }
        public string TitleOfCourtesy { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? HireDate { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string HomePhone { get; set; }
        public string Extension { get; set; }
        public byte[] Photo { get; set; }
        public string Notes { get; set; }
        public string PhotoPath { get; set; }
        public string ReportsToName { get; set; }
        public byte[] RowVersion { get; set; }
        public int? ReportsTo { get; set; }

        public string NameByFirstName
        {
            get { return FirstName + " " + LastName; }
        }

        public string NameByLastName
        {
            get
            {
                return string.IsNullOrWhiteSpace(FirstName)
                    ? LastName
                    : LastName + ", " + FirstName;
            }
        }

        public Empleado Jefe { get; set; }

        public List<Empleado> EmpleadosSubordinados { get; set; } = new List<Empleado>();

        public override string ToString()
        {
            return NameByFirstName;
        }

        public string JefeNameByLastName
        {
            get
            {
                if (Jefe == null)
                    return "N/A";

                if (string.IsNullOrEmpty(Jefe.FirstName))
                    return Jefe.LastName;

                return Jefe.LastName + ", " + Jefe.FirstName;
            }
        }

        public string JefeNameByFirstName
        {
            get { return Jefe != null ? Jefe.NameByFirstName : ""; }
        }
    }
}