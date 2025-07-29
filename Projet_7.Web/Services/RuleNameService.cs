using AutoMapper;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;

namespace Projet_7.Web.Services
{
    public class RuleNameService
    {
        private readonly IRuleNameRepository _ruleNameRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<RuleNameService> _logger;

        public RuleNameService(IRuleNameRepository ruleNameRepository, IMapper mapper, ILogger<RuleNameService> logger)
        {
            _ruleNameRepository = ruleNameRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<RuleNameDto>>> GetAllAsync()
        {
            _logger.LogInformation("Attempting to retrieve all RuleNames");
            var entities = await _ruleNameRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<RuleNameDto>>(entities);
            _logger.LogInformation("Successfully retrieved {RuleNameCount} RuleNames", dtos.Count());
            return Result<IEnumerable<RuleNameDto>>.Success(dtos);
        }

        public async Task<Result<RuleNameDto>> GetByIdAsync(int id)
        {
            _logger.LogInformation("Attempting to retrieve RuleName with ID {RuleNameId}", id);
            var entity = await _ruleNameRepository.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("RuleName with ID {RuleNameId} not found", id);
                return Result<RuleNameDto>.Failure($"The RuleName with ID {id} does not exist.");
            }
            _logger.LogInformation("Successfully retrieved RuleName with ID {RuleNameId}", id);
            return Result<RuleNameDto>.Success(_mapper.Map<RuleNameDto>(entity));
        }

        public async Task<Result<RuleNameDto>> CreateAsync(RuleNameDto dto)
        {
            _logger.LogInformation("Attempting to create new RuleName with Name: {Name}", dto.Name);
            var entity = _mapper.Map<RuleName>(dto);
            var created = await _ruleNameRepository.CreateAsync(entity);
            if (created == null || created.Id <= 0)
            {
                _logger.LogWarning("Failed to create RuleName - repository returned null or invalid ID");
                return Result<RuleNameDto>.Failure("Failed to create RuleName.");
            }
            var createdDto = _mapper.Map<RuleNameDto>(created);
            _logger.LogInformation("Successfully created RuleName with ID {RuleNameId}", created.Id);
            return Result<RuleNameDto>.Success(createdDto);
        }

        public async Task<Result<RuleNameDto>> UpdateAsync(int id, RuleNameDto dto)
        {
            _logger.LogInformation("Attempting to update RuleName with ID {RuleNameId}", id);
            var existing = await _ruleNameRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot update - RuleName with ID {RuleNameId} not found", id);
                return Result<RuleNameDto>.Failure($"The RuleName with ID {id} does not exist.");
            }
            _logger.LogDebug("Found existing RuleName {RuleNameId}, updating fields", id);
            _mapper.Map(dto, existing);
            await _ruleNameRepository.UpdateAsync(existing);
            var updatedDto = _mapper.Map<RuleNameDto>(existing);
            _logger.LogInformation("Successfully updated RuleName with ID {RuleNameId}", id);
            return Result<RuleNameDto>.Success(updatedDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete RuleName with ID {RuleNameId}", id);
            var existing = await _ruleNameRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot delete - RuleName with ID {RuleNameId} not found", id);
                return Result<bool>.Failure($"The RuleName with ID {id} does not exist.");
            }
            var deleted = await _ruleNameRepository.DeleteAsync(existing);
            if (deleted)
            {
                _logger.LogInformation("Successfully deleted RuleName with ID {RuleNameId}", id);
                return Result<bool>.Success(true);
            }
            else
            {
                _logger.LogWarning("Failed to delete RuleName with ID {RuleNameId} - repository returned false", id);
                return Result<bool>.Failure("Failed to delete RuleName.");
            }
        }
    }
}
