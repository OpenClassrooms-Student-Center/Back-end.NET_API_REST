using AutoMapper;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;

namespace Projet_7.Web.Services
{
    public class CurvePointService
    {
        private readonly ICurvePointRepository _curvePointRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CurvePointService> _logger;

        public CurvePointService(ICurvePointRepository curvePointRepository, IMapper mapper, ILogger<CurvePointService> logger)
        {
            _curvePointRepository = curvePointRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<CurvePointDto>>> GetAllAsync()
        {
            _logger.LogInformation("Attempting to retrieve all CurvePoints");
            var entities = await _curvePointRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<CurvePointDto>>(entities);
            _logger.LogInformation("Successfully retrieved {CurvePointCount} CurvePoints", dtos.Count());
            return Result<IEnumerable<CurvePointDto>>.Success(dtos);
        }

        public async Task<Result<CurvePointDto>> GetByIdAsync(int id)
        {
            _logger.LogInformation("Attempting to retrieve CurvePoint with ID {CurvePointId}", id);
            var entity = await _curvePointRepository.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("CurvePoint with ID {CurvePointId} not found", id);
                return Result<CurvePointDto>.Failure($"The CurvePoint with ID {id} does not exist.");
            }
            _logger.LogInformation("Successfully retrieved CurvePoint with ID {CurvePointId}", id);
            return Result<CurvePointDto>.Success(_mapper.Map<CurvePointDto>(entity));
        }

        public async Task<Result<CurvePointDto>> CreateAsync(CurvePointDto dto)
        {
            _logger.LogInformation("Attempting to create new CurvePoint with CurveId: {CurveId}", dto.CurveId);
            var entity = _mapper.Map<CurvePoint>(dto);
            var created = await _curvePointRepository.CreateAsync(entity);
            if (created == null || created.Id <= 0)
            {
                _logger.LogWarning("Failed to create CurvePoint - repository returned null or invalid ID");
                return Result<CurvePointDto>.Failure("Failed to create CurvePoint.");
            }
            var createdDto = _mapper.Map<CurvePointDto>(created);
            _logger.LogInformation("Successfully created CurvePoint with ID {CurvePointId}", created.Id);
            return Result<CurvePointDto>.Success(createdDto);
        }

        public async Task<Result<CurvePointDto>> UpdateAsync(int id, CurvePointDto dto)
        {
            _logger.LogInformation("Attempting to update CurvePoint with ID {CurvePointId}", id);
            var existing = await _curvePointRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot update - CurvePoint with ID {CurvePointId} not found", id);
                return Result<CurvePointDto>.Failure($"The CurvePoint with ID {id} does not exist.");
            }
            _logger.LogDebug("Found existing CurvePoint {CurvePointId}, updating fields", id);
            _mapper.Map(dto, existing);
            await _curvePointRepository.UpdateAsync(existing);
            var updatedDto = _mapper.Map<CurvePointDto>(existing);
            _logger.LogInformation("Successfully updated CurvePoint with ID {CurvePointId}", id);
            return Result<CurvePointDto>.Success(updatedDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete CurvePoint with ID {CurvePointId}", id);
            var existing = await _curvePointRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot delete - CurvePoint with ID {CurvePointId} not found", id);
                return Result<bool>.Failure($"The CurvePoint with ID {id} does not exist.");
            }
            var deleted = await _curvePointRepository.DeleteAsync(existing);
            if (deleted)
            {
                _logger.LogInformation("Successfully deleted CurvePoint with ID {CurvePointId}", id);
                return Result<bool>.Success(true);
            }
            else
            {
                _logger.LogWarning("Failed to delete CurvePoint with ID {CurvePointId} - repository returned false", id);
                return Result<bool>.Failure("Failed to delete CurvePoint.");
            }
        }
    }
}

