using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace OutDoorMedia.Model.Entities.Master
{
    public class AgencyModel
    {
        public int AgencyID { get; set; }
        public string? AgencyName { get; set; }
        public string? OwnerName { get; set; }
        public string? GSTIN { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? ValidityFrom { get; set; }
        public DateTime? ValidityTo { get; set; }
        public bool IsActive { get; set; }

        /* 🔥 SERVICES */
        public List<string> ServiceIds { get; set; } = new();

        /* Audit */
        public int ModifiedByUserId { get; set; }
        public string? ModifiedByUserName { get; set; }
        public string? ModifiedByUserTypeCd { get; set; }
        public string? ModifiedByUserTypeName { get; set; }
        public string? ModifiedIpAddress { get; set; }
    }



    public class AgencyCreateDTO
    {
        public string? AgencyName { get; set; }
        public string? OwnerName { get; set; }
        public string? GSTIN { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? ValidityFrom { get; set; }
        public DateTime? ValidityTo { get; set; }
        public bool IsActive { get; set; }

        /* 🔥 SERVICES */
        public List<string> ServiceIds { get; set; } = new();

        /* Audit */
        public int CreatedByUserId { get; set; }
        public string? CreatedByUserName { get; set; }
        public string? CreatedByUserTypeCd { get; set; }
        public string? CreatedByUserTypeName { get; set; }
        public string? CreatedIpAddress { get; set; }
    }


    public class PaginationRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchText { get; set; }
    }


    public class AgencyDeleteDTO
    {
        public int AgencyID { get; set; }
        public int DeletedByUserId { get; set; }
        public string? DeletedByUserName { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Data { get; set; }
        public int TotalCount { get; set; }
    }



    /* ================= DTO ================= */
    public class DisplayBoardCreateDTO
    {
        public int? AgencyID { get; set; }

        public string? LocationName { get; set; }
        public string? StateCode { get; set; }
       
        public string? DistrictId { get; set; }
        
        public string? City { get; set; }
        public string? LocationType { get; set; }

        public string? DisplayBoardLandmark { get; set; }
        public string? DisplayBoardSize { get; set; }
        public string? ApprovedBy { get; set; }
        public string? DisplayBoardSpecification { get; set; }
        public string? Remarks { get; set; }

        public decimal? BoardLatitude { get; set; }
        public decimal? BoardLongitude { get; set; }
        public string? PhotoPath { get; set; }

        public string? MediaType { get; set; }
       

        public DateTime? ValidityFrom { get; set; }
        public DateTime? ValidityTo { get; set; }
        public bool? IsAvailable { get; set; }

        public string? Facing { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public string? CreatedByUserId { get; set; }
        public string? CreatedByUserName { get; set; }
        public string? CreatedByUserTypeCd { get; set; }
        public string? CreatedByUserTypeName { get; set; }
        public string? CreatedIpAddress { get; set; }
        public IFormFile? photoFile { get; set; }
    }

    public class DisplayBoardUpdateDTO
    {
        public int DisplayBoardID { get; set; }
        public int? AgencyID { get; set; }
        public IFormFile? photoFile { get; set; }
        public string? LocationName { get; set; }
        public string? StateCode { get; set; }
        public string? DistrictId { get; set; }
        public string? City { get; set; }
        public string? LocationType { get; set; }

        public string? DisplayBoardLandmark { get; set; }
        public string? DisplayBoardSize { get; set; }
        public string? ApprovedBy { get; set; }
        public string? DisplayBoardSpecification { get; set; }
        public string? Remarks { get; set; }

        public decimal? BoardLatitude { get; set; }
        public decimal? BoardLongitude { get; set; }
        public string? PhotoPath { get; set; }

        public string? MediaType { get; set; }

        public DateTime? ValidityFrom { get; set; }
        public DateTime? ValidityTo { get; set; }
        public bool? IsAvailable { get; set; }

        public string? Facing { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        /* MODIFIED AUDIT */
        public string? ModifiedByUserId { get; set; }
        public string? ModifiedByUserName { get; set; }
        public string? ModifiedByUserTypeCd { get; set; }
        public string? ModifiedByUserTypeName { get; set; }
        public string? ModifiedIpAddress { get; set; }
    }

    public class DisplayBoardListDTO
    {
        public int DisplayBoardID { get; set; }

        public int? AgencyID { get; set; }
        public string? AgencyName { get; set; }
        public string? OwnerName { get; set; }
        public string? AgencyPhone { get; set; }
        public string? AgencyEmail { get; set; }

        public string? LocationName { get; set; }
        public string? City { get; set; }
        public string? LocationType { get; set; }

        public string? StateCode { get; set; }
        public string? StateName { get; set; }

        public string? DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public DateTime? ValidityFrom { get; set; }
        public DateTime? ValidityTo { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? DisplayBoardNo { get; set; }
        public string? MediaType { get; set; }
        public string? DisplayBoardSpecification { get; set; }
        public decimal RatePerMonth { get; set; }

        public bool IsAvailable { get; set; }
        public string? Facing { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string? TimeDuration { get; set; }

        public string? PhotoPath { get; set; }
        public string? ModifiedIpAddress { get; set; }
        public string? CreatedIpAddress { get; set; }
    }


    public class LedVehicleCreateDTO
    {
        public int? AgencyId { get; set; }
        public string? AgencyName { get; set; }

        public string? VehicleNo { get; set; }
        public string? OwnerName { get; set; }

        public DateTime? FitnessUpto { get; set; }
        public DateTime? InsuranceUpto { get; set; }

        public IFormFile? RcPhotoFile { get; set; }
        public string? RcPhotoPath { get; set; }

        public IFormFile? FitnessFile { get; set; }
        public string? FitnessPath { get; set; }

        public IFormFile? InsuranceFile { get; set; }
        public string? InsurancePath { get; set; }

        public string? CreatedBy { get; set; }
        public string? CreatedIpAddress { get; set; }
        public string? Specification { get; set; }
    }

    public class BusPrintingCreateDTO
    {
        public int AgencyId { get; set; }

        public string? BusNo { get; set; }
        public int? BusType { get; set; }
        public string? OwnerName { get; set; }

        public DateTime? FitnessUpto { get; set; }
        public DateTime? InsuranceUpto { get; set; }

        public IFormFile? RcPhotoFile { get; set; }
        public string? RcPhotoPath { get; set; }

        public IFormFile? FitnessFile { get; set; }
        public string? FitnessPath { get; set; }

        public IFormFile? InsuranceFile { get; set; }
        public string? InsurancePath { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedIpAddress { get; set; }
    }

    public class LedVehicleUpdateDTO
    {
        public int? VehicleId { get; set; }
        public int? AgencyId { get; set; }

        public string? VehicleNo { get; set; }
        public string? OwnerName { get; set; }

        public DateTime? FitnessUpto { get; set; }
        public DateTime? InsuranceUpto { get; set; }

        public IFormFile? RcPhotoFile { get; set; }
        public string? RcPhotoPath { get; set; }

        public IFormFile? FitnessFile { get; set; }
        public string? FitnessPath { get; set; }

        public IFormFile? InsuranceFile { get; set; }
        public string? InsurancePath { get; set; }

        public bool? IsActive { get; set; }

        public int? ModifiedBy { get; set; }

        public string? ModifiedIpAddress { get; set; }
        public string? Specification { get; set; }
    }


    public class BusPrintingUpdateDTO
    {
        public int BusId { get; set; }
        public int AgencyId { get; set; }

        public string? BusNo { get; set; }
        public int? BusType { get; set; }
        public string? OwnerName { get; set; }

        public DateTime? FitnessUpto { get; set; }
        public DateTime? InsuranceUpto { get; set; }

        public IFormFile? RcPhotoFile { get; set; }
        public string? RcPhotoPath { get; set; }

        public IFormFile? FitnessFile { get; set; }
        public string? FitnessPath { get; set; }

        public IFormFile? InsuranceFile { get; set; }
        public string? InsurancePath { get; set; }

        public bool? IsActive { get; set; }

        public int ModifiedBy { get; set; }
        public string? ModifiedIpAddress { get; set; }
    }


}
