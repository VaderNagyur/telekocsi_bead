using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NUnit.Framework;
using telekocsi_bead.Models;

namespace telekocsi_bead.Tests
{
    public class MinimalValidationTests
    {
        [Test]
        public void ReservationCreateVM_MissingRequiredFields_IsInvalid()
        {
            var vm = new ReservationCreateVM
            {
                Seats = 1
            };

            var ctx = new ValidationContext(vm);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(vm, ctx, results, validateAllProperties: true);

            Assert.That(isValid, Is.False);
            Assert.That(results.Count, Is.GreaterThan(0));
        }
    }
}
