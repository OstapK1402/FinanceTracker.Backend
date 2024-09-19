using AutoMapper;
using Task_11.BLL.Entities;
using Task_11.BLL.Interfaces.IRepository;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Services
{
    public class TransactionsTypeService : ITransactionsTypeService
    {
        private readonly ITransactionsTypeRepository _typeRepository;
        private readonly IMapper _mapper;

        public TransactionsTypeService(ITransactionsTypeRepository typeRepository, IMapper mapper) 
        {
            _typeRepository = typeRepository;
            _mapper = mapper;
        }

        public async Task<bool> Create(TransactionsTypeDTO modelDTO, CancellationToken token)
        {
            modelDTO.TypeId = 0;

            var transactionType = _mapper.Map<TransactionsType>(modelDTO);

            return await _typeRepository.CreateAsync(transactionType, token);
        }

        public async Task<bool> Delete(int id, CancellationToken token)
        {
            var transactionType = await _typeRepository.GetByIdAsync(id, token);

            if (transactionType == null)
            {
                throw new KeyNotFoundException("TransactionsType not found!");
            }

            return await _typeRepository.Delete(transactionType, token);
        }

        public async Task<IEnumerable<TransactionsTypeDTO>> GetAll(CancellationToken token)
        {
            return _mapper.Map<IEnumerable<TransactionsTypeDTO>>(await _typeRepository.GetAllAsync(token));
        }

        public async Task<IEnumerable<TransactionsTypeDTO>> GetAllByIncome(bool isIncome, CancellationToken token)
        {
            var types = _mapper.Map<IEnumerable<TransactionsTypeDTO>>(await _typeRepository.GetAllAsync(token));

            return types.Where(x => x.IsIncome == isIncome).ToList();
        }

        public async Task<TransactionsTypeDTO> GetById(int id, CancellationToken token)
        {
            var transactionType = await _typeRepository.GetByIdAsync(id, token);

            if (transactionType == null)
            {
                throw new KeyNotFoundException("TransactionsType not found!");
            }

            return _mapper.Map<TransactionsTypeDTO>(transactionType);
        }

        public async Task<TransactionsTypeDTO> GetByName(string name, CancellationToken token)
        {
            var transactionType = await _typeRepository.GetByNameAsync(name, token);

            if (transactionType == null)
            {
                throw new KeyNotFoundException("TransactionsType not found!");
            }

            return _mapper.Map<TransactionsTypeDTO>(transactionType);
        }

        public async Task<bool> TransactionsTypeExist(int id, CancellationToken token)
        {
            var transactionsType = await _typeRepository.GetByIdAsync(id, token);

            return transactionsType != null;
        }

        public async Task<bool> TransactionsTypeNameCheck(string typeName, CancellationToken token)
        {
            var allTransactionsType = await _typeRepository.GetAllAsync(token);

            return allTransactionsType.Where(x => x.Name.ToUpper() == typeName.ToUpper()).Any();
        }

        public async Task<bool> Update(TransactionsTypeDTO modelDTO, CancellationToken token)
        {
            var transactionType = await _typeRepository.GetByIdAsync(modelDTO.TypeId, token);

            if (transactionType == null)
            { 
                throw new KeyNotFoundException("TransactionsType not found!"); 
            }

            transactionType = _mapper.Map<TransactionsType>(modelDTO);

            return await _typeRepository.Update(transactionType, token);
        }
    }
}