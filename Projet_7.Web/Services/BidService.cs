using AutoMapper;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;

namespace Projet_7.Web.Services
{
    public class BidService
    {
        private readonly IBidRepository _bidRepository;
        private readonly IMapper _mapper;

        public BidService(IBidRepository bidRepository, IMapper mapper)
        {
            _bidRepository = bidRepository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<BidDto>>> GetAllAsync()
        {
            var bidEntities = await _bidRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<BidDto>>(bidEntities);
            return Result<IEnumerable<BidDto>>.Success(dtos);
        }

        public async Task<Result<BidDto>> GetByIdAsync(int bidId)
        {
            var bidEntity = await _bidRepository.GetByIdAsync(bidId);
            if (bidEntity == null)
                return Result<BidDto>.Failure($"The Bid with ID {bidId} does not exist.");
            return Result<BidDto>.Success(_mapper.Map<BidDto>(bidEntity));
        }

        public async Task<Result<BidDto>> CreateAsync(BidDto bidDto)
        {
            var bidEntity = _mapper.Map<Bid>(bidDto);
            bidEntity.CreationName = "CurrentUser";

            var createdEntity = await _bidRepository.CreateAsync(bidEntity);
            if (createdEntity == null || createdEntity.Id <= 0)
                return Result<BidDto>.Failure("Failed to create Bid.");

            var createdDto = _mapper.Map<BidDto>(createdEntity);
            return Result<BidDto>.Success(createdDto);
        }

        public async Task<Result<BidDto>> UpdateAsync(int bidId, BidDto bidDto)
        {
            var existingBid = await _bidRepository.GetByIdAsync(bidId);
            if (existingBid == null)
                return Result<BidDto>.Failure($"The Bid with ID {bidId} does not exist.");

            _mapper.Map(bidDto, existingBid);
            existingBid.RevisionDate = DateTime.UtcNow;
            existingBid.RevisionName = "CurrentUser";

            await _bidRepository.UpdateAsync(existingBid);

            var updatedBidDto = _mapper.Map<BidDto>(existingBid);
            return Result<BidDto>.Success(updatedBidDto);
        }

        public async Task<Result<bool>> DeleteAsync(int bidId)
        {
            var existingBid = await _bidRepository.GetByIdAsync(bidId);
            if (existingBid == null)
                return Result<bool>.Failure($"The Bid with ID {bidId} does not exist.");

            var deleted = await _bidRepository.DeleteAsync(existingBid);
            return deleted ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to delete Bid.");
        }
    }
}

