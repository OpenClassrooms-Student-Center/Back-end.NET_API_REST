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

        public RatingService(IRatingRepository ratingRepository, IMapper mapper)
        {
            _ratingRepository = ratingRepository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<RatingDto>>> GetAllAsync()
        {
            var entities = await _ratingRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<RatingDto>>(entities);
            return Result<IEnumerable<RatingDto>>.Success(dtos);
        }

        public async Task<Result<RatingDto>> GetByIdAsync(int id)
        {
            var entity = await _ratingRepository.GetByIdAsync(id);
            if (entity == null)
                return Result<RatingDto>.Failure($"The Rating with ID {id} does not exist.");
            return Result<RatingDto>.Success(_mapper.Map<RatingDto>(entity));
        }

        public async Task<Result<RatingDto>> CreateAsync(RatingDto dto)
        {
            var entity = _mapper.Map<Rating>(dto);
            var created = await _ratingRepository.CreateAsync(entity);
            if (created == null || created.Id <= 0)
                return Result<RatingDto>.Failure("Failed to create Rating.");
            return Result<RatingDto>.Success(_mapper.Map<RatingDto>(created));
        }

        public async Task<Result<RatingDto>> UpdateAsync(int id, RatingDto dto)
        {
            var existing = await _ratingRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<RatingDto>.Failure($"The Rating with ID {id} does not exist.");
            _mapper.Map(dto, existing);

            await _ratingRepository.UpdateAsync(existing);
            return Result<RatingDto>.Success(_mapper.Map<RatingDto>(existing));
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var existing = await _ratingRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<bool>.Failure($"The Rating with ID {id} does not exist.");
            var deleted = await _ratingRepository.DeleteAsync(existing);
            return deleted ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to delete Rating.");
        }
    }
}
