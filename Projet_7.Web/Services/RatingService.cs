using AutoMapper;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;

namespace Projet_7.Web.Services
{
    public class RatingService
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<RatingService> _logger;

        public RatingService(IRatingRepository ratingRepository, IMapper mapper, ILogger<RatingService> logger)
        {
            _ratingRepository = ratingRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<RatingDto>>> GetAllAsync()
        {
            _logger.LogInformation("Attempting to retrieve all Ratings");
            var entities = await _ratingRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<RatingDto>>(entities);
            _logger.LogInformation("Successfully retrieved {RatingCount} Ratings", dtos.Count());
            return Result<IEnumerable<RatingDto>>.Success(dtos);
        }

        public async Task<Result<RatingDto>> GetByIdAsync(int id)
        {
            _logger.LogInformation("Attempting to retrieve Rating with ID {RatingId}", id);
            var entity = await _ratingRepository.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("Rating with ID {RatingId} not found", id);
                return Result<RatingDto>.Failure($"The Rating with ID {id} does not exist.");
            }
            _logger.LogInformation("Successfully retrieved Rating with ID {RatingId}", id);
            return Result<RatingDto>.Success(_mapper.Map<RatingDto>(entity));
        }

        public async Task<Result<RatingDto>> CreateAsync(RatingDto dto)
        {
            _logger.LogInformation("Attempting to create new Rating with MoodysRating: {MoodysRating}", dto.MoodysRating);
            var entity = _mapper.Map<Rating>(dto);
            var created = await _ratingRepository.CreateAsync(entity);
            if (created == null || created.Id <= 0)
            {
                _logger.LogWarning("Failed to create Rating - repository returned null or invalid ID");
                return Result<RatingDto>.Failure("Failed to create Rating.");
            }
            var createdDto = _mapper.Map<RatingDto>(created);
            _logger.LogInformation("Successfully created Rating with ID {RatingId}", created.Id);
            return Result<RatingDto>.Success(createdDto);
        }

        public async Task<Result<RatingDto>> UpdateAsync(int id, RatingDto dto)
        {
            _logger.LogInformation("Attempting to update Rating with ID {RatingId}", id);
            var existing = await _ratingRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot update - Rating with ID {RatingId} not found", id);
                return Result<RatingDto>.Failure($"The Rating with ID {id} does not exist.");
            }
            _logger.LogDebug("Found existing Rating {RatingId}, updating fields", id);
            _mapper.Map(dto, existing);
            await _ratingRepository.UpdateAsync(existing);
            var updatedDto = _mapper.Map<RatingDto>(existing);
            _logger.LogInformation("Successfully updated Rating with ID {RatingId}", id);
            return Result<RatingDto>.Success(updatedDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete Rating with ID {RatingId}", id);
            var existing = await _ratingRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot delete - Rating with ID {RatingId} not found", id);
                return Result<bool>.Failure($"The Rating with ID {id} does not exist.");
            }
            var deleted = await _ratingRepository.DeleteAsync(existing);
            if (deleted)
            {
                _logger.LogInformation("Successfully deleted Rating with ID {RatingId}", id);
                return Result<bool>.Success(true);
            }
            else
            {
                _logger.LogWarning("Failed to delete Rating with ID {RatingId} - repository returned false", id);
                return Result<bool>.Failure("Failed to delete Rating.");
            }
        }
    }
}
