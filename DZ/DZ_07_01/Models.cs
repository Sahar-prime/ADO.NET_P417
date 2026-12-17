using System;

namespace MailingListApp.Models
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CountryId { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public int CityId { get; set; }
    }

    public class Section
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class PromotionalItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int SectionId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
