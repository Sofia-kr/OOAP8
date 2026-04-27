using System;
using System.Collections.Generic;
using System.Text;

namespace OOAPLAB8
{
    public class PhoneBookEntry : IEquatable<PhoneBookEntry>
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public PhoneBookEntry(string name, string phoneNumber, string email = "")
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as PhoneBookEntry);
        }

        public bool Equals(PhoneBookEntry other)
        {
            if (other is null) return false;
            return Name == other.Name &&
                   PhoneNumber == other.PhoneNumber &&
                   Email == other.Email;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, PhoneNumber, Email);
        }

        public override string ToString()
        {
            return $"{Name,-20} | {PhoneNumber,-15} | {Email}";
        }
    }
}
