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
        private readonly ILogger<BidService> _logger;   

        public BidService(IBidRepository bidRepository, IMapper mapper, ILogger<BidService> logger)
        {
            _bidRepository = bidRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<BidDto>>> GetAllAsync()
        {
            _logger.LogInformation("Attempting to retrieve all Bids");

            var bidEntities = await _bidRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<BidDto>>(bidEntities);

            _logger.LogInformation("Successfully retrieved {BidCount} Bids", dtos.Count());
            return Result<IEnumerable<BidDto>>.Success(dtos);
        }

        public async Task<Result<BidDto>> GetByIdAsync(int bidId)
        {
            _logger.LogInformation("Attempting to retrieve Bid with ID {BidId}", bidId);

            var bidEntity = await _bidRepository.GetByIdAsync(bidId);
            if (bidEntity == null)
            { 
                _logger.LogWarning("Bid with ID {BidId} not found", bidId);
                return Result<BidDto>.Failure($"The Bid with ID {bidId} does not exist.");
            }

            _logger.LogInformation("Successfully retrieved Bid with ID {BidId}", bidId);
            return Result<BidDto>.Success(_mapper.Map<BidDto>(bidEntity));
        }

        public async Task<Result<BidDto>> CreateAsync(BidDto bidDto)
        {
            _logger.LogInformation("Attempting to create new Bid with Account: {Account}, Type: {BidType}",
                bidDto.Account, bidDto.BidType);

            var bidEntity = _mapper.Map<Bid>(bidDto);
            bidEntity.CreationName = "CurrentUser";

            var createdEntity = await _bidRepository.CreateAsync(bidEntity);
            if (createdEntity == null || createdEntity.Id <= 0)
            {
                _logger.LogWarning("Failed to create Bid - repository returned null or invalid ID");
                return Result<BidDto>.Failure("Failed to create Bid.");
            }

            var createdDto = _mapper.Map<BidDto>(createdEntity);
            _logger.LogInformation("Successfully created Bid with ID {BidId}", createdEntity.Id);
            return Result<BidDto>.Success(createdDto);
        }

        public async Task<Result<BidDto>> UpdateAsync(int bidId, BidDto bidDto)
        {
            _logger.LogInformation("Attempting to update Bid with ID {BidId}", bidId);

            var existingBid = await _bidRepository.GetByIdAsync(bidId);
            if (existingBid == null)
            {
                _logger.LogWarning("Cannot update - Bid with ID {BidId} not found", bidId);
                return Result<BidDto>.Failure($"The Bid with ID {bidId} does not exist.");
            }

            _logger.LogDebug("Found existing Bid {BidId}, updating fields", bidId);
            _mapper.Map(bidDto, existingBid);
            existingBid.RevisionDate = DateTime.UtcNow;
            existingBid.RevisionName = "CurrentUser";

            await _bidRepository.UpdateAsync(existingBid);

            var updatedBidDto = _mapper.Map<BidDto>(existingBid);
            _logger.LogInformation("Successfully updated Bid with ID {BidId}", bidId);
            return Result<BidDto>.Success(updatedBidDto);
        }

        public async Task<Result<bool>> DeleteAsync(int bidId)
        {
            _logger.LogInformation("Attempting to delete Bid with ID {BidId}", bidId);

            var existingBid = await _bidRepository.GetByIdAsync(bidId);
            if (existingBid == null)
            {
                _logger.LogWarning("Cannot delete - Bid with ID {BidId} not found", bidId);
                return Result<bool>.Failure($"The Bid with ID {bidId} does not exist.");
            }

            var deleted = await _bidRepository.DeleteAsync(existingBid);
            if (deleted)
            {
                _logger.LogInformation("Successfully deleted Bid with ID {BidId}", bidId);
                return Result<bool>.Success(true);
            }
            else
            {
                _logger.LogWarning("Failed to delete Bid with ID {BidId} - repository returned false", bidId);
                return Result<bool>.Failure("Failed to delete Bid.");
            }
        }
    }
}

