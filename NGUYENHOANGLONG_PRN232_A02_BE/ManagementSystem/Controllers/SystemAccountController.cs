using ManagementSystem.repository.Entites;
using ManagementSystem.repository.Models;
using ManagementSystem.Service.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ManagementSystem.repository.DTOs;

namespace ManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SystemAccountController : ControllerBase
    {
        private readonly ISystemAccountService _accountService;

        public SystemAccountController(ISystemAccountService accountService)
        {
            _accountService = accountService;
        }
        [HttpGet]
        [EnableQuery]
        public async Task<IActionResult> GetSystemAccounts()
        {
            try
            {
                var accounts = await _accountService.GetAllAccountsAsync();
                var response = new ResponseModel<IEnumerable<SystemAccount>>
                {
                    StatusCode = 200,
                    Message = "Lấy danh sách tài khoản thành công",
                    Data = accounts
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseModel<object>
                {
                    StatusCode = 500,
                    Message = $"Lỗi máy chủ nội bộ: {ex.Message}",
                    Data = null
                });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSystemAccount(int id)
        {
            try
            {
                var account = await _accountService.GetAccountByIdAsync(id);

                if (account == null)
                {
                    return NotFound(new ResponseModel<object>
                    {
                        StatusCode = 404,
                        Message = "Không tìm thấy tài khoản.",
                        Data = null
                    });
                }

                return Ok(new ResponseModel<SystemAccount>
                {
                    StatusCode = 200,
                    Message = "Lấy thông tin tài khoản thành công",
                    Data = account
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseModel<object>
                {
                    StatusCode = 500,
                    Message = $"Lỗi máy chủ nội bộ: {ex.Message}",
                    Data = null
                });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSystemAccount(int id, [FromBody] AccountDTO accountDto)
        {
            try
            {
                var existingAccount = await _accountService.GetAccountByIdAsync(id);
                if (existingAccount == null)
                {
                    return NotFound(new ResponseModel<object>
                    {
                        StatusCode = 404,
                        Message = "Không tìm thấy tài khoản để cập nhật.",
                        Data = null
                    });
                }

                existingAccount.AccountName = accountDto.AccountName;
                existingAccount.AccountEmail = accountDto.AccountEmail;
                existingAccount.AccountRole = accountDto.AccountRole;

                if (!string.IsNullOrEmpty(accountDto.AccountPassword))
                {
                    existingAccount.AccountPassword = accountDto.AccountPassword;
                }

                bool result = await _accountService.UpdateAccountAsync(existingAccount);

                if (result)
                {
                    return Ok(new ResponseModel<SystemAccount>
                    {
                        StatusCode = 200,
                        Message = "Cập nhật tài khoản thành công",
                        Data = existingAccount
                    });
                }

                return StatusCode(500, new ResponseModel<object>
                {
                    StatusCode = 500,
                    Message = "Cập nhật tài khoản thất bại.",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseModel<object>
                {
                    StatusCode = 500,
                    Message = $"Lỗi máy chủ nội bộ: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PostSystemAccount([FromBody] AccountDTO accountDto)
        {
            var existing = await _accountService.GetAccountByEmailAsync(accountDto.AccountEmail);
            if (existing != null)
            {
                return BadRequest(new ResponseModel<object>
                {
                    StatusCode = 400,
                    Message = "Email đã tồn tại trong hệ thống.",
                    Data = null
                });
            }

            try
            {
                var newAccount = new SystemAccount
                {
                    AccountName = accountDto.AccountName,
                    AccountEmail = accountDto.AccountEmail,
                    AccountRole = accountDto.AccountRole,
                    AccountPassword = accountDto.AccountPassword
                };

                var createdAccount = await _accountService.CreateAccountAsync(newAccount);

                var response = new ResponseModel<SystemAccount>
                {
                    StatusCode = 201,
                    Message = "Tạo tài khoản thành công",
                    Data = createdAccount
                };

                return CreatedAtAction(nameof(GetSystemAccount), new { id = createdAccount.AccountId }, response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseModel<object>
                {
                    StatusCode = 500,
                    Message = $"Lỗi máy chủ nội bộ: {ex.Message}",
                    Data = null
                });
            }
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSystemAccount(int id)
        {
            try
            {
                var account = await _accountService.GetAccountByIdAsync(id);
                if (account == null)
                {
                    return NotFound(new ResponseModel<object>
                    {
                        StatusCode = 404,
                        Message = "Không tìm thấy tài khoản.",
                        Data = null
                    });
                }

                bool deleted = await _accountService.DeleteAccountAsync(id);

                if (deleted)
                {
                    return Ok(new ResponseModel<object>
                    {
                        StatusCode = 200,
                        Message = "Xóa tài khoản thành công",
                        Data = null
                    });
                }
                else
                {
                    return BadRequest(new ResponseModel<object>
                    {
                        StatusCode = 400,
                        Message = "Không thể xóa tài khoản này vì đã có bài viết.",
                        Data = null
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseModel<object>
                {
                    StatusCode = 500,
                    Message = $"Lỗi máy chủ nội bộ: {ex.Message}",
                    Data = null
                });
            }
        }
    }
}