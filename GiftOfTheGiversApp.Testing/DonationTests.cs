using Microsoft.VisualStudio.TestTools.UnitTesting;
using GiftOfTheGiversApp.Models;
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using GiftOfTheGiversApp.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversApp.Tests
{
    [TestClass]
    public class DonationTests
    {
        [TestMethod]
        public void Donation_Date_Defaults_To_CurrentDate()
        {
            // Arrange & Act
            var donation = new Donation();

            // Assert
            // The Date should be "close to" now (within 2 seconds)
            var timeDifference = DateTime.Now - donation.Date;
            Assert.IsTrue(timeDifference.TotalSeconds < 2, "Date property did not default to current time");
        }
    }
}


namespace GiftOfTheGiversApp.Tests
{
    [TestClass]
    public class DonationValidationTests
    {
        private IList<ValidationResult> ValidateModel(Donation donation)
        {
            var validationResults = new List<ValidationResult>();
            var ctx = new ValidationContext(donation, null, null);
            Validator.TryValidateObject(donation, ctx, validationResults, true);
            return validationResults;
        }

        [TestMethod]
        public void Donation_ShouldFail_WhenRequiredFieldsMissing()
        {
            // Arrange: create donation without required fields
            var donation = new Donation
            {
                Quantity = 10
            };

            // Act
            var results = ValidateModel(donation);

            // Assert: we expect validation errors
            Assert.IsTrue(results.Count > 0, "Validation should fail when required fields are missing.");
        }

        [TestMethod]
        public void Donation_ShouldPass_WhenAllFieldsProvided()
        {
            // Arrange
            var donation = new Donation
            {
                DonorName = "John Doe",
                ResourceType = "Food",
                Quantity = 10
            };

            // Act
            var results = ValidateModel(donation);

            // Assert: we expect no validation errors
            Assert.AreEqual(0, results.Count, "Validation should pass when all required fields are filled.");
        }
    }
}
