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

        public CurvePointService(ICurvePointRepository curvePointRepository, IMapper mapper)
        {
            _curvePointRepository = curvePointRepository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<CurvePointDto>>> GetAllAsync()
        {
            var entities = await _curvePointRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<CurvePointDto>>(entities);
            return Result<IEnumerable<CurvePointDto>>.Success(dtos);
        }

        public async Task<Result<CurvePointDto>> GetByIdAsync(int id)
        {
            var entity = await _curvePointRepository.GetByIdAsync(id);
            if (entity == null)
                return Result<CurvePointDto>.Failure($"The CurvePoint with ID {id} does not exist.");
            return Result<CurvePointDto>.Success(_mapper.Map<CurvePointDto>(entity));
        }

        public async Task<Result<CurvePointDto>> CreateAsync(CurvePointDto dto)
        {
            var entity = _mapper.Map<CurvePoint>(dto);
            var created = await _curvePointRepository.CreateAsync(entity);
            if (created == null || created.Id <= 0)
                return Result<CurvePointDto>.Failure("Failed to create CurvePoint.");
            return Result<CurvePointDto>.Success(_mapper.Map<CurvePointDto>(created));
        }

        public async Task<Result<CurvePointDto>> UpdateAsync(int id, CurvePointDto dto)
        {
            var existing = await _curvePointRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<CurvePointDto>.Failure($"The CurvePoint with ID {id} does not exist.");
            _mapper.Map(dto, existing);
            await _curvePointRepository.UpdateAsync(existing);
            return Result<CurvePointDto>.Success(_mapper.Map<CurvePointDto>(existing));
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var existing = await _curvePointRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<bool>.Failure($"The CurvePoint with ID {id} does not exist.");
            var deleted = await _curvePointRepository.DeleteAsync(existing);
            return deleted ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to delete CurvePoint.");
        }
    }
}

