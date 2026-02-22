using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IRepository<User> _repository;
    private readonly IMapper _mapper;

    public UsersController(IRepository<User> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _repository.GetAllAsync();
        // تبدیل لیست Entity به لیست DTO
        var userDtos = _mapper.Map<List<UserResponseDto>>(users);
        return Ok(userDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null)
            return NotFound(new { message = "کاربر یافت نشد" });

        var userDto = _mapper.Map<UserResponseDto>(user);
        return Ok(userDto);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        // پیشنهاد: جستجو بهتر است از طریق Query Parameter باشد نه Route
        var users = await _repository.SearchAsync(keyword);
        var userDtos = _mapper.Map<List<UserResponseDto>>(users);
        return Ok(userDtos);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        // تبدیل DTO به Entity
        var user = _mapper.Map<User>(dto);

        // فیلدهای سیستمی که نباید از کاربر گرفته شوند
        user.Id = Guid.NewGuid();

        var created = await _repository.CreateAsync(user);

        // برگرداندن Entity ساخته شده به صورت DTO
        var response = _mapper.Map<UserResponseDto>(created);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateUserDto dto)
    {
        var existingUser = await _repository.GetByIdAsync(dto.Id);
        if (existingUser == null)
            return NotFound(new { message = "کاربر یافت نشد" });

        // آپدیت دستی فیلدها (یا استفاده از Mapper با تنظیمات خاص)
        existingUser.FullName = dto.FullName;
        existingUser.Email = dto.Email;
        existingUser.PhoneNumber = dto.PhoneNumber;
        existingUser.DateOfBirth = dto.DateOfBirth;
        existingUser.PlaceOfBirth = dto.PlaceOfBirth;
        existingUser.Address = dto.Address;

        var updated = await _repository.UpdateAsync(existingUser);
        var response = _mapper.Map<UserResponseDto>(updated);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        // حذف منطقی باید در Repository انجام شود
        var result = await _repository.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "کاربر یافت نشد یا حذف شکست خورد" });

        return NoContent(); // کد 204 برای حذف موفق
    }
}