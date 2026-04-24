using CleanTeeth.Domain.Exceptions;
using CleanTeeth.Domain.ValueObjects;
using System.Xml.Linq;

namespace CleanTeeth.Domain.Entities
{
    public class Patient
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public Email Email { get; private set; } = null!;

        private Patient() { }
        public Patient(string name, Email email)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"The {nameof(name)} is required");
            }

            if (email is null)
            {
                throw new BusinessRuleException($"The {nameof(name)} is required");
            }

            Name = name;
            Email = email;
            Id = Guid.CreateVersion7();
        }

        public void UpdateName(string name)
        {
            EnforceNameBusinessRules(name);
            Name = name;
        }

        public void GetEmail(Email email)
        {
            Email = email;
        }

        public void UpdateEmail(Email email)
        {
            EnforceEmailBusinessRules(email);
            Email = email;
        }

        private void EnforceNameBusinessRules(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"The {nameof(name)} is required");
            }

            Name = name;
        }

        private void EnforceEmailBusinessRules(Email email)
        {
            email.ToString();

            if (string.IsNullOrWhiteSpace(email.ToString()))
            {
                throw new BusinessRuleException($"The {nameof(email)} is required");
            }

            if (!email.ToString().Contains("@"))
            {
                throw new BusinessRuleException($"The {nameof(email)} should has a format of @");
            }

            Email = email;  
        }
    }
}