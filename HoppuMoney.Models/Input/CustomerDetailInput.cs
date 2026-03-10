using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class CustomerDetailInput
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateOnly Anniversary { get; set; }
        public string BloodGroup { get; set; }
        public int FamilyMembers { get; set; }
        public DateTime RegisterDate { get; set; }
        public string ProfilePath { get; set; }
        public Guid ReferredBy { get; set; }
        public Guid? RegisterBy { get; set; }
    }
}
