using AutoMapper;
using Task_11.BLL.Entities;
using Task_11.BLL.Interfaces.IRepository;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Services
{
    public class FinancialOperationService : IFinancialOperationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FinancialOperationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Create(FinancialOperationDTO modelDTO, CancellationToken token)
        {
            modelDTO.OperationId = 0;

            var financialOperation = _mapper.Map<FinancialOperation>(modelDTO);

            await _unitOfWork.FinancialOperation.CreateAsync(financialOperation, token);

            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<bool> Delete(int id, CancellationToken token)
        {
            var financialOperation = await _unitOfWork.FinancialOperation.GetByIdAsync(id, token);

            if (financialOperation == null)
            {
                throw new KeyNotFoundException("FinancialOperation not found!");
            }

            await _unitOfWork.FinancialOperation.DeleteAsync(financialOperation, token);

            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<IEnumerable<FinancialOperationDTO>> GetAll(CancellationToken token)
        {
            return _mapper.Map<IEnumerable<FinancialOperationDTO>>(await _unitOfWork.FinancialOperation.GetAllAsync(token));
        }

        public async Task<FinancialOperationDTO> GetById(int id, CancellationToken token)
        {
            var financialOperation = await _unitOfWork.FinancialOperation.GetByIdAsync(id, token);

            if (financialOperation == null)
            {
                throw new KeyNotFoundException("FinancialOperation not found!");
            }

            return _mapper.Map<FinancialOperationDTO>(financialOperation);
        }

        public async Task<IEnumerable<FinancialOperationDTO>> GetAllByDate(DateTime date, CancellationToken token)
        {
            var financialOperation = await _unitOfWork.FinancialOperation.GetAllByDateAsync(date, token);

            if (financialOperation == null)
            {
                throw new KeyNotFoundException("FinancialOperation not found!");
            }

            return _mapper.Map<IEnumerable<FinancialOperationDTO>>(financialOperation);
        }

        public async Task<bool> Update(FinancialOperationDTO modelDTO, CancellationToken token)
        {
            var financialOperation = await _unitOfWork.FinancialOperation.GetByIdAsync(modelDTO.OperationId, token);

            if (financialOperation == null)
            {
                throw new KeyNotFoundException("FinancialOperation not found!");
            }

            financialOperation = _mapper.Map<FinancialOperation>(modelDTO);

            await _unitOfWork.FinancialOperation.UpdateAsync(financialOperation, token);

            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<bool> FinancialOperationExist(int id, CancellationToken token)
        {
            var financialOperation = await _unitOfWork.FinancialOperation.GetByIdAsync(id, token);

            return financialOperation != null;
        }

        public async Task<IEnumerable<FinancialOperationDTO>> GetAllIsIncomeForDate(DateTime date, bool isIncome,  CancellationToken token)
        {
            var allOperations = await _unitOfWork.FinancialOperation.GetAllByDateAsync(date, token);

            return _mapper.Map<IEnumerable<FinancialOperationDTO>>(allOperations.Where(x => x.TransactionsType.IsIncome == isIncome));
        }

        public async Task<IEnumerable<FinancialOperationDTO>> GetAllByPeriod(DateTime startDate, DateTime endDate, CancellationToken token)
        {
            var financialOperation = await _unitOfWork.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token);

            if (financialOperation == null)
            {
                throw new KeyNotFoundException("FinancialOperation not found!");
            }

            return _mapper.Map<IEnumerable<FinancialOperationDTO>>(financialOperation);
        }

        public async Task<IEnumerable<FinancialOperationDTO>> GetAllIsIncomeForPeriod(DateTime startDate, DateTime endDate, bool isIncome, CancellationToken token)
        {
            var allOperations = await _unitOfWork.FinancialOperation.GetAllByPeriodAsync(startDate, endDate, token);

            return _mapper.Map<IEnumerable<FinancialOperationDTO>>(allOperations.Where(x => x.TransactionsType.IsIncome == isIncome));
        }
    }
}
