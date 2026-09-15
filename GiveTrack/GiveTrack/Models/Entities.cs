using System;

namespace GiveTrack.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string EmployeeNumber { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } // "Admin" or "Staff"
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class Donor
    {
        public int DonorId { get; set; }
        public string Name { get; set; }
        public string ContactInfo { get; set; }
        public bool IsAnonymous { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
    }

    public class School
    {
        public int SchoolId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactInfo { get; set; }
    }

    public class Item
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } // populated on join reads
        public string Unit { get; set; }
        public int CurrentStock { get; set; }
        public int LowStockThreshold { get; set; }
    }

    public class Donation
    {
        public int DonationId { get; set; }
        public int? DonorId { get; set; }
        public string DonorName { get; set; } // "Anonymous" when DonorId is null
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public DateTime DonationDate { get; set; }
        public int LoggedByUserId { get; set; }
    }

    public class Distribution
    {
        public int DistributionId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public int SchoolId { get; set; }
        public string SchoolName { get; set; } // populated on join reads
        public DateTime DistributionDate { get; set; }
        public int LoggedByUserId { get; set; }
    }
}
