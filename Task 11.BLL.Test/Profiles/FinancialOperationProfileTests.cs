using Microsoft.VisualStudio.TestTools.UnitTesting;
using Task_11.BLL.Profiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using System.ComponentModel.DataAnnotations;
using Task_11.BLL.Entities;
using Task_11.BLL.Models.DTO;
using System.Diagnostics.CodeAnalysis;

namespace Task_11.BLL.Profiles.Tests
{
    [TestClass()]
    public class FinancialOperationProfileTests
    {
        private IMapper mapper;
        private ValidationContext validationContext;

        [TestInitialize]
        public void Initialize()
        {
            var config = new MapperConfiguration(cnf =>
            {
                cnf.AddProfile<FinancialOperationProfile>();
            });

            mapper = config.CreateMapper();
        }

        [TestMethod()]
        public void FinancialOperationProfile_ConfigurationIsValid()
        {
            mapper.ConfigurationProvider.AssertConfigurationIsValid();
        }

        //[TestMethod()]
        //public void FinancialOperationAmount_Required_ThrowsValidationError()
        //{
        //    //arrange
        //    var financialOperation = new FinancialOperation
        //    {
        //        Id = 1,
        //        Amount = 0,
        //        OperationDate = DateTime.Now,
        //        TransactionsTypeId = 1,
        //        Description = "Test"
        //    };
        //    var validationResult = new List<ValidationResult>();

        //    //act
        //    var financialOperationDTO = mapper.Map<FinancialOperationDTO>(financialOperation);
        //    validationContext = new ValidationContext(financialOperationDTO);
        //    var isValid = Validator.TryValidateObject(financialOperationDTO, validationContext, validationResult);

        //    //assert
        //    Assert.IsFalse(isValid);
        //    Assert.IsTrue(validationResult.Any(x => x.ErrorMessage == "The Amount not filled"));
        //}

        //[TestMethod()]
        //public void FinancialOperationAmount_Range_ThrowsValidationError()
        //{
        //    //arrange
        //    var financialOperation = new FinancialOperation
        //    {
        //        Id = 1,
        //        Amount = 0,
        //        OperationDate = DateTime.Now,
        //        TransactionsTypeId = 1,
        //        Description = "Test"
        //    };
        //    var validationResult = new List<ValidationResult>();

        //    //act
        //    var financialOperationDTO = mapper.Map<FinancialOperationDTO>(financialOperation);
        //    validationContext = new ValidationContext(financialOperationDTO);
        //    var isValid = Validator.TryValidateObject(financialOperationDTO, validationContext, validationResult, true);

        //    //assert
        //    Assert.IsTrue(isValid);
        //    Assert.IsTrue(validationResult.Any(x => x.ErrorMessage == "Amount must be greater than zero"));
        //}

        //[TestMethod()]
        //public void FinancialOperationOperationDate_Required_ThrowsValidationError()
        //{
        //    //arrange
        //    var financialOperation = new FinancialOperation
        //    {
        //        Id = 1,
        //        Amount = 200,
        //        OperationDate = default,
        //        TransactionsTypeId = 1,
        //        Description = "Test"
        //    };
        //    var validationResult = new List<ValidationResult>();

        //    //act
        //    var financialOperationDTO = mapper.Map<FinancialOperationDTO>(financialOperation);
        //    validationContext = new ValidationContext(financialOperationDTO);
        //    var isValid = Validator.TryValidateObject(financialOperationDTO, validationContext, validationResult, true);

        //    //assert
        //    Assert.IsFalse(isValid);
        //    Assert.IsTrue(validationResult.Any(x => x.ErrorMessage == "The Operation Date is not filled"));
        //}

        //[TestMethod()]
        //public void FinancialOperationTransactionsTypeId_Required_ThrowsValidationError()
        //{
        //    //arrange
        //    var financialOperation = new FinancialOperation
        //    {
        //        Id = 1,
        //        Amount = 200,
        //        OperationDate = DateTime.Now,
        //        TransactionsTypeId = 0,
        //        Description = "Test"
        //    };
        //    var validationResult = new List<ValidationResult>();

        //    //act
        //    var financialOperationDTO = mapper.Map<FinancialOperationDTO>(financialOperation);
        //    validationContext = new ValidationContext(financialOperationDTO);
        //    var isValid = Validator.TryValidateObject(financialOperationDTO, validationContext, validationResult, true);

        //    //assert
        //    Assert.IsFalse(isValid);
        //    Assert.IsTrue(validationResult.Any(x => x.ErrorMessage == "The Transactions Type Id is not filled"));
        //}

        [TestMethod()]
        public void FinancialOperationTransactionsTypeId_StringLength_ThrowsValidationError()
        {
            //arrange
            var financialOperation = new FinancialOperation
            {
                Id = 1,
                Amount = 200,
                OperationDate = DateTime.Now,
                TransactionsTypeId = 1,
                Description = new string('t', 301)
            };
            var validationResult = new List<ValidationResult>();

            //act
            var financialOperationDTO = mapper.Map<FinancialOperationDTO>(financialOperation);
            validationContext = new ValidationContext(financialOperationDTO);
            var isValid = Validator.TryValidateObject(financialOperationDTO, validationContext, validationResult, true);

            //assert
            Assert.IsFalse(isValid);
            Assert.IsTrue(validationResult.Any(x => x.ErrorMessage == "The Description length must be from 0 to 300 characters"));
        }
    }
}