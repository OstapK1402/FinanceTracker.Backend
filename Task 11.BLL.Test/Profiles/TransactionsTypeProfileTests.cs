using AutoMapper;
using System.ComponentModel.DataAnnotations;
using Task_11.BLL.Entities;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Profiles.Tests
{
    [TestClass()]
    public class TransactionsTypeProfileTests
    {
        private IMapper mapper;
        private ValidationContext validationContext;

        [TestInitialize]
        public void Initialize()
        {
            var config = new MapperConfiguration(cnf =>
            {
                cnf.AddProfile<TransactionsTypeProfile>();
            });

            mapper = config.CreateMapper();
        }

        [TestMethod()]
        public void TransactionsTypeProfile_ConfigurationIsValid()
        {
            mapper.ConfigurationProvider.AssertConfigurationIsValid();
        }

        [DataRow ("")]
        [DataRow (null)]
        [TestMethod()]
        public void TransactionsTypeName_Required_ThrowsValidationError(string name)
        {
            //arrange
            var transactionsType = new TransactionsType
            {
                Id = 1,
                Name = name,
                IsIncome = true
            };
            var validationResult = new List<ValidationResult>();

            //act
            TransactionsTypeDTO transactionsTypeDTO = mapper.Map<TransactionsTypeDTO>(transactionsType);
            validationContext = new ValidationContext(transactionsTypeDTO);
            var isValid = Validator.TryValidateObject(transactionsTypeDTO, validationContext, validationResult);

            //assert
            Assert.IsFalse(isValid);
            Assert.IsTrue(validationResult.Any(x => x.ErrorMessage == "The Name is not filled"));
        }

        [TestMethod()]
        public void TransactionsTypeProfile_TransactionsTypeToTransactionsTypeDTO_IsValid()
        {
            //arrange
            var transactionsType = new TransactionsType
            {
                Id = 1,
                Name = "Test",
                IsIncome = true
            };

            //act
            var transactionsTypeDTO = mapper.Map<TransactionsTypeDTO>(transactionsType);

            //assert
            Assert.IsNotNull(transactionsTypeDTO);
            Assert.AreEqual(transactionsType.Id, transactionsTypeDTO.TypeId);
            Assert.AreEqual(transactionsType.Name, transactionsTypeDTO.Name);
            Assert.AreEqual(transactionsType.IsIncome, transactionsTypeDTO.IsIncome);
        }

        [TestMethod()]
        public void TransactionsTypeProfile_TransactionsTypeDTOToTransactionsType_IsValid()
        {
            //arrange
            var transactionsTypeDTO = new TransactionsTypeDTO
            {
                TypeId = 1,
                Name = "Test",
                IsIncome = false
            };

            //act
            var transactionsType = mapper.Map<TransactionsType>(transactionsTypeDTO);

            //assert
            Assert.IsNotNull(transactionsType);
            Assert.AreEqual(transactionsType.Id, transactionsTypeDTO.TypeId);
            Assert.AreEqual(transactionsType.Name, transactionsTypeDTO.Name);
            Assert.AreEqual(transactionsType.IsIncome, transactionsTypeDTO.IsIncome);
        }
    }
}