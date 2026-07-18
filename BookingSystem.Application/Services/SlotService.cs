using AutoMapper;
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Results;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Application.Services
{
    // Service responsible for slot-related business logic
    public class SlotService
    {
        private readonly ISlotRepository _slotRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Constructor injection of dependencies
        public SlotService(ISlotRepository slotRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _slotRepository = slotRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Create a slot
        public async Task<Result<SlotResponseDto>> CreateSlotAsync(SlotRequestDto dto, CancellationToken cancellationToken = default)
        {
            var entity = _mapper.Map<BookingSlot>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedDate = DateTime.UtcNow;
            await _slotRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<SlotResponseDto>.Success(_mapper.Map<SlotResponseDto>(entity));
        }

        // Get all slots
        public async Task<IEnumerable<SlotResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _slotRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<SlotResponseDto>>(entities);
        }

        // Get by id
        public async Task<Result<SlotResponseDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _slotRepository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return Result<SlotResponseDto>.Failure("NotFound");
            return Result<SlotResponseDto>.Success(_mapper.Map<SlotResponseDto>(entity));
        }

        // Update slot
        public async Task<Result<SlotResponseDto>> UpdateAsync(Guid id, SlotRequestDto dto, CancellationToken cancellationToken = default)
        {
            var entity = await _slotRepository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return Result<SlotResponseDto>.Failure("NotFound");
            entity.SlotDate = dto.SlotDate;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            _slotRepository.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<SlotResponseDto>.Success(_mapper.Map<SlotResponseDto>(entity));
        }

        // Delete slot
        public async Task<Result<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _slotRepository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return Result<bool>.Failure("NotFound");
            _slotRepository.Delete(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }

        // Get available slots
        public async Task<IEnumerable<SlotResponseDto>> GetAvailableAsync(DateTime? date = null, CancellationToken cancellationToken = default)
        {
            var entities = await _slotRepository.GetAvailableSlotsAsync(date, cancellationToken);
            return _mapper.Map<IEnumerable<SlotResponseDto>>(entities);
        }
    }
}
