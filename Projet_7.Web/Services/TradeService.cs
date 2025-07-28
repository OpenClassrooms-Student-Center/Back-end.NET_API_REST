using AutoMapper;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;

namespace Projet_7.Web.Services
{
    public class TradeService
    {
        private readonly ITradeRepository _tradeRepository;
        private readonly IMapper _mapper;

        public TradeService(ITradeRepository tradeRepository, IMapper mapper)
        {
            _tradeRepository = tradeRepository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<TradeDto>>> GetAllAsync()
        {
            var entities = await _tradeRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<TradeDto>>(entities);
            return Result<IEnumerable<TradeDto>>.Success(dtos);
        }

        public async Task<Result<TradeDto>> GetByIdAsync(int id)
        {
            var entity = await _tradeRepository.GetByIdAsync(id);
            if (entity == null)
                return Result<TradeDto>.Failure($"The Trade with ID {id} does not exist.");
            return Result<TradeDto>.Success(_mapper.Map<TradeDto>(entity));
        }

        public async Task<Result<TradeDto>> CreateAsync(TradeDto dto)
        {
            var entity = _mapper.Map<Trade>(dto);
            var created = await _tradeRepository.CreateAsync(entity);
            if (created == null || created.Id <= 0)
                return Result<TradeDto>.Failure("Failed to create Trade.");
            return Result<TradeDto>.Success(_mapper.Map<TradeDto>(created));
        }

        public async Task<Result<TradeDto>> UpdateAsync(int id, TradeDto dto)
        {
            var existing = await _tradeRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<TradeDto>.Failure($"The Trade with ID {id} does not exist.");
            _mapper.Map(dto, existing);
            await _tradeRepository.UpdateAsync(existing);
            return Result<TradeDto>.Success(_mapper.Map<TradeDto>(existing));
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var existing = await _tradeRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<bool>.Failure($"The Trade with ID {id} does not exist.");
            var deleted = await _tradeRepository.DeleteAsync(existing);
            return deleted ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to delete Trade.");
        }
    }
}
