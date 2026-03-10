using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HoppuMoney.Entities;

namespace HoppuMoney.Models.Input
{
    public class UserInput
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }

        public Guid CityId { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }

        public Guid RoleId { get; set; }
        public bool Verified { get; set; }
        public bool IsDelete { get; set; }




    }
}
