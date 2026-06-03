using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using OutDoorMedia.Model.Entities.ODTransaction;
using OutDoorMedia.Repository.BaseRepository;
using OutDoorMedia.Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

namespace OutDoorMedia.Repository.Repositories.Repository
{
    public class ODTransactionRepository : OutDoorMediaRepositoryBase, IODTransaction
    {
        public ODTransactionRepository(IOutDoorMediaDBConnectionFactory OutDoorMediaDBConnectionFactory) : base(OutDoorMediaDBConnectionFactory)
        {

        }

        public async Task<string> SaveAsync(OutDoorCounterModel model, List<FileUploadModel> files)
        {
            var dt = new DataTable();
            dt.Columns.Add("display_board_id", typeof(int));
            dt.Columns.Add("description", typeof(string));
            dt.Columns.Add("media_unit_count", typeof(int));
            dt.Columns.Add("rate_per_unit", typeof(decimal));
            dt.Columns.Add("amount", typeof(decimal));

            //foreach (var d in model.DetailList)
            //{
            //    dt.Rows.Add(d.display_board_id, d.description, d.media_unit_count, d.rate_per_unit, d.amount);
            //}

            var fileTable = new DataTable();

            fileTable.Columns.Add("sno", typeof(int));
            fileTable.Columns.Add("id", typeof(Guid));
            fileTable.Columns.Add("financial_year", typeof(string));
            fileTable.Columns.Add("categary_cd", typeof(string));
            fileTable.Columns.Add("file_desc", typeof(string));
            fileTable.Columns.Add("link_name", typeof(string));
            fileTable.Columns.Add("file_data", typeof(byte[]));
            fileTable.Columns.Add("file_size_in_bytes", typeof(decimal));
            fileTable.Columns.Add("content_type", typeof(string));
            fileTable.Columns.Add("file_path", typeof(string));
            fileTable.Columns.Add("enable_status", typeof(string));

            if (files != null)
            {
                foreach (var f in files)
                {
                    fileTable.Rows.Add(
                       f.sno,
    f.id,
    f.financial_year,
    f.categary_cd,
    f.file_desc,
    f.link_name,
    null,
    f.file_size_in_bytes,
    f.content_type,
    f.file_path,
    f.enable_status
);
                }
            }

            var param = new DynamicParameters();

            param.Add("@job_id", model.job_id);
            param.Add("@financial_year", model.financial_year);

            param.Add("@client_ref_id", model.client_ref_id);
            param.Add("@avak_ref_id", model.avak_ref_id);
            param.Add("@is_client_dpr", model.is_client_dpr);
            param.Add("@ref_no", model.ref_no);
            param.Add("@od_servicetype_id", model.od_servicetype_id);
            param.Add("@subject", model.subject);

            param.Add("@StartDate", model.StartDate);
            param.Add("@EndDate", model.EndDate);
            param.Add("@ref_date", model.ref_date);
            param.Add("@receipt_date", model.receipt_date);

            param.Add("@client_cd", model.client_cd);
            param.Add("@client_name", model.client_name);
            param.Add("@office_address", model.office_address);

            param.Add("@Billing_client_cd", model.Billing_client_cd);
            param.Add("@Billing_client_name", model.Billing_client_name);
            param.Add("@Billing_address", model.Billing_address);
            param.Add("@Billing_base_dept_code", model.Billing_base_dept_code);
            param.Add("@Billing_office_level_code", model.Billing_office_level_code);
            param.Add("@Billing_office_code", model.Billing_office_code);
            param.Add("@Billing_officer_code", model.Billing_officer_code);
            param.Add("@Billing_district_code", model.Billing_district_code);
            param.Add("@Billing_section_code", model.Billing_section_code);
            param.Add("@Billing_client_prarup_code", model.Billing_client_prarup_code);

            param.Add("@section_code", model.section_code);
            param.Add("@base_dept_code", model.base_dept_code);
            param.Add("@office_level_code", model.office_level_code);
            param.Add("@office_code", model.office_code);
            param.Add("@officer_code", model.officer_code);
            param.Add("@district_code", model.district_code);

            param.Add("@remarks", model.remarks);
            param.Add("@upload_doc_path", model.upload_doc_path);

            //param.Add("@commission_percentage", model.commission_percentage);
            //param.Add("@commission_amount", model.commission_amount);
            //param.Add("@amount_with_commission", model.amount_with_commission);
            //param.Add("@gst_percentage", model.gst_percentage);
            //param.Add("@gst_amount", model.gst_amount);
            //param.Add("@toatl_amount", model.toatl_amount);

            param.Add("@ip_address", model.ip_address);
            param.Add("@entry_by_user_id", model.entry_by_user_id);
            param.Add("@entry_user_name", model.entry_user_name);
            param.Add("@entry_by_user_type_cd", model.entry_by_user_type_cd);
            param.Add("@modify_by_user_type_cd", model.modify_by_user_type_cd);
            param.Add("@action_by_section_cd", model.action_by_section_cd);
            param.Add("@forward_to_section_cd", model.forward_to_section_cd);
            param.Add("@user_type_cd", model.user_type_cd);
            param.Add("@FileList", fileTable.AsTableValuedParameter("dbo.ODM_FileUploadType"));

            //param.Add("@DetailList", dt.AsTableValuedParameter("dbo.OutDoorCounterDetailType"));

            // using var con = Connection.CreateConnection();

            return await Connection.QueryFirstOrDefaultAsync<string>(
                "ODM_LV_Counter_Save",
                param,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<string> SaveDbCounter(OutDoorDBCounterModel model)
        {
            var dt = new DataTable();
            dt.Columns.Add("display_board_id", typeof(int));
            dt.Columns.Add("description", typeof(string));
            dt.Columns.Add("media_unit_count", typeof(int));
            dt.Columns.Add("rate_per_unit", typeof(decimal));
            dt.Columns.Add("amount", typeof(decimal));

            //foreach (var d in model.DetailList)
            //{
            //    dt.Rows.Add(d.display_board_id, d.description, d.media_unit_count, d.rate_per_unit, d.amount);
            //}

            var param = new DynamicParameters();

            param.Add("@job_id", model.job_id);
            param.Add("@financial_year", model.financial_year);

            param.Add("@client_ref_id", model.client_ref_id);
            param.Add("@avak_ref_id", model.avak_ref_id);
            param.Add("@is_client_dpr", model.is_client_dpr);
            param.Add("@ref_no", model.ref_no);
            param.Add("@od_servicetype_id", model.od_servicetype_id);
            param.Add("@subject", model.subject);

            param.Add("@StartDate", model.StartDate);
            param.Add("@EndDate", model.EndDate);
            param.Add("@ref_date", model.ref_date);
            param.Add("@receipt_date", model.receipt_date);

            param.Add("@client_cd", model.client_cd);
            param.Add("@client_name", model.client_name);
            param.Add("@office_address", model.office_address);

            param.Add("@Billing_client_cd", model.Billing_client_cd);
            param.Add("@Billing_client_name", model.Billing_client_name);
            param.Add("@Billing_address", model.Billing_address);
            param.Add("@Billing_base_dept_code", model.Billing_base_dept_code);
            param.Add("@Billing_office_level_code", model.Billing_office_level_code);
            param.Add("@Billing_office_code", model.Billing_office_code);
            param.Add("@Billing_district_code", model.Billing_district_code);
            param.Add("@Billing_section_code", model.Billing_section_code);
            param.Add("@Billing_client_prarup_code", model.Billing_client_prarup_code);

            param.Add("@section_code", model.section_code);
            param.Add("@base_dept_code", model.base_dept_code);
            param.Add("@office_level_code", model.office_level_code);
            param.Add("@office_code", model.office_code);
            param.Add("@district_code", model.district_code);

            param.Add("@remarks", model.remarks);
            param.Add("@upload_doc_path", model.upload_doc_path);

            //param.Add("@commission_percentage", model.commission_percentage);
            //param.Add("@commission_amount", model.commission_amount);
            //param.Add("@amount_with_commission", model.amount_with_commission);
            //param.Add("@gst_percentage", model.gst_percentage);
            //param.Add("@gst_amount", model.gst_amount);
            //param.Add("@toatl_amount", model.toatl_amount);

            param.Add("@ip_address", model.ip_address);
            param.Add("@entry_by_user_id", model.entry_by_user_id);
            param.Add("@entry_user_name", model.entry_user_name);
            param.Add("@no_of_media_count", model.no_of_media_count);

            //param.Add("@DetailList", dt.AsTableValuedParameter("dbo.OutDoorCounterDetailType"));

            // using var con = Connection.CreateConnection();

            return await Connection.QueryFirstOrDefaultAsync<string>(
                "sp_OutDoor_DB_Counter_Save",
                param,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<string> SaveBusCounter(OutDoorBusCounterModel model)
        {
            var dt = new DataTable();
            dt.Columns.Add("display_board_id", typeof(int));
            dt.Columns.Add("description", typeof(string));
            dt.Columns.Add("media_unit_count", typeof(int));
            dt.Columns.Add("rate_per_unit", typeof(decimal));
            dt.Columns.Add("amount", typeof(decimal));

            //foreach (var d in model.DetailList)
            //{
            //    dt.Rows.Add(d.display_board_id, d.description, d.media_unit_count, d.rate_per_unit, d.amount);
            //}

            var param = new DynamicParameters();

            param.Add("@job_id", model.job_id);
            param.Add("@financial_year", model.financial_year);

            param.Add("@client_ref_id", model.client_ref_id);
            param.Add("@avak_ref_id", model.avak_ref_id);
            param.Add("@is_client_dpr", model.is_client_dpr);
            param.Add("@ref_no", model.ref_no);
            param.Add("@od_servicetype_id", model.od_servicetype_id);
            param.Add("@subject", model.subject);

            param.Add("@StartDate", model.StartDate);
            param.Add("@EndDate", model.EndDate);
            param.Add("@ref_date", model.ref_date);
            param.Add("@receipt_date", model.receipt_date);

            param.Add("@client_cd", model.client_cd);
            param.Add("@client_name", model.client_name);
            param.Add("@office_address", model.office_address);

            param.Add("@Billing_client_cd", model.Billing_client_cd);
            param.Add("@Billing_client_name", model.Billing_client_name);
            param.Add("@Billing_address", model.Billing_address);
            param.Add("@Billing_base_dept_code", model.Billing_base_dept_code);
            param.Add("@Billing_office_level_code", model.Billing_office_level_code);
            param.Add("@Billing_office_code", model.Billing_office_code);
            param.Add("@Billing_district_code", model.Billing_district_code);
            param.Add("@Billing_section_code", model.Billing_section_code);
            param.Add("@Billing_client_prarup_code", model.Billing_client_prarup_code);

            param.Add("@section_code", model.section_code);
            param.Add("@base_dept_code", model.base_dept_code);
            param.Add("@office_level_code", model.office_level_code);
            param.Add("@office_code", model.office_code);
            param.Add("@district_code", model.district_code);

            param.Add("@remarks", model.remarks);
            param.Add("@upload_doc_path", model.upload_doc_path);

            //param.Add("@commission_percentage", model.commission_percentage);
            //param.Add("@commission_amount", model.commission_amount);
            //param.Add("@amount_with_commission", model.amount_with_commission);
            //param.Add("@gst_percentage", model.gst_percentage);
            //param.Add("@gst_amount", model.gst_amount);
            //param.Add("@toatl_amount", model.toatl_amount);

            param.Add("@ip_address", model.ip_address);
            param.Add("@entry_by_user_id", model.entry_by_user_id);
            param.Add("@entry_user_name", model.entry_user_name);
            param.Add("@no_of_bus", model.no_of_bus);

            //param.Add("@DetailList", dt.AsTableValuedParameter("dbo.OutDoorCounterDetailType"));

            // using var con = Connection.CreateConnection();

            return await Connection.QueryFirstOrDefaultAsync<string>(
                "sp_OutDoor_BUS_Counter_Save",
                param,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<int> SaveJobAllocation(ODMJobAllocationModel model)
        {
            var dt = new DataTable();

            dt.Columns.Add("financial_year");
            dt.Columns.Add("avak_ref_id");
            dt.Columns.Add("job_no");
            //dt.Columns.Add("ro_no", typeof(int));
            //dt.Columns.Add("wo_no");
            dt.Columns.Add("wo_date", typeof(DateTime));
            dt.Columns.Add("dpr_job_ref_no");

            dt.Columns.Add("vendor_id");
            dt.Columns.Add("vendor_name");
            dt.Columns.Add("vendor_cate_id");
            dt.Columns.Add("vendor_cate");

            dt.Columns.Add("display_board_id", typeof(int));
            dt.Columns.Add("description");
            dt.Columns.Add("rate", typeof(decimal));
            dt.Columns.Add("media_unit_count", typeof(int));
            dt.Columns.Add("no_of_spot", typeof(int));
            dt.Columns.Add("total_rate", typeof(decimal));

            dt.Columns.Add("start_date", typeof(DateTime));
            dt.Columns.Add("end_date", typeof(DateTime));

            dt.Columns.Add("entry_ip_address");
            //dt.Columns.Add("entry_date", typeof(DateTime));
            //dt.Columns.Add("entry_time");
            dt.Columns.Add("entry_by_user_id");
            dt.Columns.Add("entry_by_username");

            foreach (var d in model.DetailList)
            {
                dt.Rows.Add(
                    d.financial_year, d.avak_ref_id, d.job_no, d.wo_date, d.dpr_job_ref_no,
                    d.vendor_id, d.vendor_name, d.vendor_cate_id, d.vendor_cate,
                    d.display_board_id, d.description, d.rate, d.media_unit_count, d.no_of_spot, d.total_rate,
                    d.start_date, d.end_date,
                    d.entry_ip_address, d.entry_by_user_id, d.entry_by_username
                );
            }

            var param = new DynamicParameters();

            param.Add("@main_id", model.main_id);
            param.Add("@financial_year", model.financial_year);
            param.Add("@avak_ref_id", model.avak_ref_id);
            param.Add("@job_no", model.job_no);
            //param.Add("@ro_no", model.ro_no);
            param.Add("@wo_subject", model.wo_subject);
            param.Add("@dpr_job_ref_no", model.dpr_job_ref_no);
            //param.Add("@wo_no", model.wo_no);
            param.Add("@wo_date", model.wo_date);

            param.Add("@vendor_id", model.vendor_id);
            param.Add("@vendor_name", model.vendor_name);
            param.Add("@client_cd", model.client_cd);
            param.Add("@Billing_Client_cd", model.Billing_Client_cd);
            param.Add("@Billing_office_code", model.Billing_office_code);
            param.Add("@client_grp_cd", model.client_grp_cd);
            param.Add("@od_servicetype_id", model.od_servicetype_id);

            param.Add("@start_date", model.start_date);
            param.Add("@end_date", model.end_date);

            param.Add("@Commision_Percentage", model.Commision_Percentage);
            param.Add("@commission_amount", model.commission_amount);
            param.Add("@amount_with_commission", model.amount_with_commission);
            param.Add("@gst_percentage", model.gst_percentage);
            param.Add("@gst_amount", model.gst_amount);
            param.Add("@toatl_amount", model.toatl_amount);

            param.Add("@entry_ip_address", model.entry_ip_address);
            //param.Add("@entry_date", model.entry_date);
            //param.Add("@entry_time", model.entry_time);
            param.Add("@entry_by_user_id", model.entry_by_user_id);
            param.Add("@entry_by_username", model.entry_by_username);

            param.Add("@DetailList", dt.AsTableValuedParameter("dbo.ODM_JobAllocation_SubType"));

            return  await Connection.QueryFirstOrDefaultAsync<int>(
                "sp_ODM_JobAllocation_Save",
                param,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<string> SaveDBAsync(OutDoorDBCounterModel model, List<FileUploadModel> files)
        {
            var fileTable = new DataTable();

            fileTable.Columns.Add("sno", typeof(int));
            fileTable.Columns.Add("id", typeof(Guid));
            fileTable.Columns.Add("financial_year", typeof(string));
            fileTable.Columns.Add("categary_cd", typeof(string));
            fileTable.Columns.Add("file_desc", typeof(string));
            fileTable.Columns.Add("link_name", typeof(string));
            fileTable.Columns.Add("file_data", typeof(byte[]));
            fileTable.Columns.Add("file_size_in_bytes", typeof(decimal));
            fileTable.Columns.Add("content_type", typeof(string));
            fileTable.Columns.Add("file_path", typeof(string));
            fileTable.Columns.Add("enable_status", typeof(string));

            if (files != null)
            {
                foreach (var f in files)
                {
                    fileTable.Rows.Add(
                        f.sno,
                        f.id,
                        f.financial_year,
                        f.categary_cd,
                        f.file_desc,
                        f.link_name,
                        null,
                        f.file_size_in_bytes,
                        f.content_type,
                        f.file_path,
                        f.enable_status
                    );
                }
            }

            var param = new DynamicParameters();

            param.Add("@job_id", model.job_id);
            param.Add("@financial_year", model.financial_year);

            param.Add("@client_ref_id", model.client_ref_id);
            param.Add("@avak_ref_id", model.avak_ref_id);
            param.Add("@is_client_dpr", model.is_client_dpr);
            param.Add("@ref_no", model.ref_no);
            param.Add("@od_servicetype_id", model.od_servicetype_id);
            param.Add("@subject", model.subject);

            param.Add("@StartDate", model.StartDate);
            param.Add("@EndDate", model.EndDate);
            param.Add("@ref_date", model.ref_date);
            param.Add("@receipt_date", model.receipt_date);

            param.Add("@client_cd", model.client_cd);
            param.Add("@client_name", model.client_name);
            param.Add("@office_address", model.office_address);

            param.Add("@Billing_client_cd", model.Billing_client_cd);
            param.Add("@Billing_client_name", model.Billing_client_name);
            param.Add("@Billing_address", model.Billing_address);
            param.Add("@Billing_base_dept_code", model.Billing_base_dept_code);
            param.Add("@Billing_office_level_code", model.Billing_office_level_code);
            param.Add("@Billing_office_code", model.Billing_office_code);
            param.Add("@Billing_officer_code", model.Billing_officer_code);
            param.Add("@Billing_district_code", model.Billing_district_code);
            param.Add("@Billing_section_code", model.Billing_section_code);
            param.Add("@Billing_client_prarup_code", model.Billing_client_prarup_code);

            param.Add("@section_code", model.section_code);
            param.Add("@base_dept_code", model.base_dept_code);
            param.Add("@office_level_code", model.office_level_code);
            param.Add("@office_code", model.office_code);
            param.Add("@officer_code", model.officer_code);
            param.Add("@district_code", model.district_code);

            param.Add("@remarks", model.remarks);
            param.Add("@upload_doc_path", model.upload_doc_path);
            param.Add("@no_of_media_count", model.no_of_media_count);

            param.Add("@ip_address", model.ip_address);
            param.Add("@entry_by_user_id", model.entry_by_user_id);
            param.Add("@entry_user_name", model.entry_user_name);
            param.Add("@entry_by_user_type_cd", model.entry_by_user_type_cd);
            param.Add("@modify_by_user_type_cd", model.modify_by_user_type_cd);
            param.Add("@action_by_section_cd", model.action_by_section_cd);
            param.Add("@forward_to_section_cd", model.forward_to_section_cd);
            param.Add("@user_type_cd", model.user_type_cd);

            param.Add("@FileList", fileTable.AsTableValuedParameter("dbo.ODM_FileUploadType"));

            return await Connection.QueryFirstOrDefaultAsync<string>(
                "ODM_DB_Counter_Save",
                param,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> SaveLVJobAllocation(ODMLVJobAllocationModel model)
        {
            var dt = new DataTable();

            dt.Columns.Add("financial_year");
            dt.Columns.Add("avak_ref_id");
            dt.Columns.Add("job_no");
            //dt.Columns.Add("ro_no", typeof(int));
            //dt.Columns.Add("wo_no");
            dt.Columns.Add("wo_date", typeof(DateTime));
            dt.Columns.Add("dpr_job_ref_no");

            dt.Columns.Add("vendor_id");
            dt.Columns.Add("vendor_name");
            dt.Columns.Add("vendor_cate_id");
            dt.Columns.Add("vendor_cate");

            dt.Columns.Add("display_board_id", typeof(int));
            dt.Columns.Add("description");
            dt.Columns.Add("rate", typeof(decimal));
            dt.Columns.Add("media_unit_count", typeof(int));
            dt.Columns.Add("no_of_spot", typeof(int));
            dt.Columns.Add("total_rate", typeof(decimal));

            dt.Columns.Add("start_date", typeof(DateTime));
            dt.Columns.Add("end_date", typeof(DateTime));

            dt.Columns.Add("entry_ip_address");
            //dt.Columns.Add("entry_date", typeof(DateTime));
            //dt.Columns.Add("entry_time");
            dt.Columns.Add("entry_by_user_id");
            dt.Columns.Add("entry_by_username");

            foreach (var d in model.DetailList)
            {
                dt.Rows.Add(
                    d.financial_year, d.avak_ref_id, d.job_no, d.wo_date, d.dpr_job_ref_no,
                    d.vendor_id, d.vendor_name, d.vendor_cate_id, d.vendor_cate,
                    d.led_vehicle_id, d.description, d.rate, d.no_of_vehicle, d.no_of_programme, d.total_rate,
                    d.start_date, d.end_date,
                    d.entry_ip_address, d.entry_by_user_id, d.entry_by_username
                );
            }

            var param = new DynamicParameters();

            //param.Add("@main_id", model.main_id);
            param.Add("@financial_year", model.financial_year);
            param.Add("@avak_ref_id", model.avak_ref_id);
            param.Add("@job_no", model.job_no);
            //param.Add("@ro_no", model.ro_no);
            param.Add("@wo_subject", model.wo_subject);
            param.Add("@dpr_job_ref_no", model.dpr_job_ref_no);
            //param.Add("@wo_no", model.wo_no);
            param.Add("@wo_date", model.wo_date);

            param.Add("@vendor_id", model.vendor_id);
            param.Add("@vendor_name", model.vendor_name);
            param.Add("@client_cd", model.client_cd);
            param.Add("@Billing_Client_cd", model.Billing_Client_cd);
            param.Add("@Billing_office_code", model.Billing_office_code);
            param.Add("@client_grp_cd", model.client_grp_cd);
            param.Add("@od_servicetype_id", model.od_servicetype_id);

            param.Add("@start_date", model.start_date);
            param.Add("@end_date", model.end_date);

            param.Add("@Commision_Percentage", model.Commision_Percentage);
            param.Add("@commission_amount", model.commission_amount);
            param.Add("@amount_with_commission", model.amount_with_commission);
            param.Add("@gst_percentage", model.gst_percentage);
            param.Add("@gst_amount", model.gst_amount);
            param.Add("@toatl_amount", model.toatl_amount);

            param.Add("@entry_ip_address", model.entry_ip_address);
            //param.Add("@entry_date", model.entry_date);
            //param.Add("@entry_time", model.entry_time);
            param.Add("@entry_by_user_id", model.entry_by_user_id);
            param.Add("@entry_by_username", model.entry_by_username);

            param.Add("@DetailList", dt.AsTableValuedParameter("dbo.ODM_JobAllocation_SubType"));

            return await Connection.QueryFirstOrDefaultAsync<int>(
                "sp_ODM_LV_JobAllocation_Save",
                param,
                commandType: CommandType.StoredProcedure);
        }

        //public async Task<ODMJobAllocationModel> GetJobAllocation(int? id)
        //{
        //    using var multi = await Connection.QueryMultipleAsync(
        //        "sp_ODM_JobAllocation_Get",
        //        new { main_id = id },
        //        commandType: CommandType.StoredProcedure);

        //    var main = await multi.ReadFirstAsync<ODMJobAllocationModel>();
        //    main.DetailList = (await multi.ReadAsync<ODMJobAllocationSubModel>()).ToList();

        //    return main;
        //}



        //public async Task<object> GetJobAllocation(int? id)
        //{
        //    using var multi = await Connection.QueryMultipleAsync(
        //        "sp_ODM_JobAllocation_Get",
        //        new { main_id = id },
        //        commandType: CommandType.StoredProcedure);

        //    if (id == null)
        //    {
        //        var list = (await multi.ReadAsync<ODMJobAllocationModel>()).ToList();
        //        return list;
        //    }

        //    var main = await multi.ReadFirstOrDefaultAsync<ODMJobAllocationModel>();

        //    if (main == null)
        //        return null;

        //    main.DetailList = (await multi.ReadAsync<ODMJobAllocationSubModel>()).ToList();

        //    return main;
        //}




        public async Task<object> GetJobAllocation(int? id, int? agencyId)
        {
            using var multi = await Connection.QueryMultipleAsync(
                "sp_ODM_JobAllocation_Get",
                new { main_id = id, agency_id=agencyId },
                commandType: CommandType.StoredProcedure);

            var mains = (await multi.ReadAsync<ODMJobAllocationModel>()).ToList();
            var subs = (await multi.ReadAsync<ODMJobAllocationSubModel>()).ToList();

            // ✅ LIST MODE
            if (id == null)
            {
                foreach (var m in mains)
                {
                    m.DetailList = subs
                        .Where(s => s.main_id == m.main_id)
                        .ToList();
                }

                return mains;
            }

            // ✅ EDIT MODE
            var main = mains.FirstOrDefault();
            if (main == null)
                return null;

            main.DetailList = subs
                .Where(s => s.main_id == main.main_id)
                .ToList();

            return main;
        }


        //public async Task<object> GetLVJobAllocation(int? id, int? agencyId)
        //{
        //    using var multi = await Connection.QueryMultipleAsync(
        //        "sp_ODM_LVJobAllocation_Get",
        //        new { main_id = id, agency_id = agencyId },
        //        commandType: CommandType.StoredProcedure);

        //    var mains = (await multi.ReadAsync<ODMLVJobAllocationModel>()).ToList();
        //    var subs = (await multi.ReadAsync<ODMLVJobAllocationSubModel>()).ToList();

        //    // ✅ LIST MODE
        //    if (id == null)
        //    {
        //        foreach (var m in mains)
        //        {
        //            m.DetailList = subs
        //                .Where(s => s.wo_no == m.wo_no)
        //                .ToList();
        //        }

        //        return mains;
        //    }

        //    // ✅ EDIT MODE
        //    var main = mains.FirstOrDefault();
        //    if (main == null)
        //        return null;

        //    main.DetailList = subs
        //        .Where(s => s.wo_no == main.wo_no)
        //        .ToList();

        //    return main;
        //}


        public async Task<object> GetLVJobAllocation(int? id, int? agencyId)
        {
            using var multi = await Connection.QueryMultipleAsync(
                "sp_ODM_LVJobAllocation_Get",
                new { main_id = id, agency_id = agencyId },
                commandType: CommandType.StoredProcedure);

            var mains = (await multi.ReadAsync<ODMLVJobAllocationModel>()).ToList();
            var subs = (await multi.ReadAsync<ODMLVJobAllocationSubModel>()).ToList();

            // ✅ LIST MODE
            if (id == null)
            {
                if (mains.Any())
                {
                    foreach (var m in mains)
                    {
                        m.DetailList = subs
                            .Where(s => s.wo_no == m.wo_no)
                            .ToList();
                    }

                    return mains;
                }
                else
                {
                    // If no main records but subs exist
                    return subs;
                }
            }

            // ✅ EDIT MODE
            var main = mains.FirstOrDefault();

            if (main != null)
            {
                main.DetailList = subs
                    .Where(s => s.wo_no == main.wo_no)
                    .ToList();

                return main;
            }

            // If main not found but subs exist
            if (subs.Any())
            {
                return new
                {
                    main = (ODMJobAllocationModel)null,
                    DetailList = subs
                };
            }

            return null;
        }


        public async Task<object> GetLVWo(int? agencyId)
        {
            using var multi = await Connection.QueryMultipleAsync(
                "sp_ODM_LVWorkOrder_Get",
                new { agency_id = agencyId },
                commandType: CommandType.StoredProcedure);

            var mains = (await multi.ReadAsync()).ToList();
            
           
             

            

            return mains;
        }

        public async Task<IEnumerable<dynamic>> GetLVWorkorderPrint(
    string financialYear,
    string jobNo,
    string avakRefId,
    string woNo,
    int agency_id
    )
        {
            var result = await Connection.QueryAsync(
                "ODM_LV_Workorder_Print",
                new
                {
                    financial_year = financialYear,
                    job_no = jobNo,
                    avak_ref_id = avakRefId,
                    wo_no = woNo,
                    //audit_all = auditAll,
                    agency_id= agency_id
                },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        //public async Task<object> GetLVWoDetail(string wono,string jobno)
        //{
        //    using var multi = await Connection.QueryMultipleAsync(
        //        "sp_ODM_LVWODetail_Get",
        //        new { jobno= jobno , wono = wono },
        //        commandType: CommandType.StoredProcedure);

        //    var subs = (await multi.ReadAsync<ODMLVJobAllocationSubModel>()).ToList();






        //    return subs;
        //}

        public async Task<object> GetLVWoDetail(string wono, string jobno)
        {
            using var multi = await Connection.QueryMultipleAsync(
                "sp_ODM_LVWODetail_Get",
                new { jobno = jobno, wono = wono },
                commandType: CommandType.StoredProcedure);

            var subs = (await multi.ReadAsync()).ToList(); // dynamic

            return subs;
        }

        public async Task<object> GetSBJobAllocation(int? id, int? agencyId)
        {
            using var multi = await Connection.QueryMultipleAsync(
                "sp_ODM_SBJobAllocation_Get",
                new { main_id = id, agency_id = agencyId },
                commandType: CommandType.StoredProcedure);

            var mains = (await multi.ReadAsync<ODMSBJobAllocationModel>()).ToList();
            var subs = (await multi.ReadAsync<ODMSBJobAllocationSubModel>()).ToList();

            // ✅ LIST MODE
            if (id == null)
            {
                foreach (var m in mains)
                {
                    m.DetailList = subs
                        .Where(s => s.main_id == m.main_id)
                        .ToList();
                }

                return mains;
            }

            // ✅ EDIT MODE
            var main = mains.FirstOrDefault();
            if (main == null)
                return null;

            main.DetailList = subs
                .Where(s => s.main_id == main.main_id)
                .ToList();

            return main;
        }


        public async Task<object> GetOutDoorCounter(int? id)
        {
            var data = await Connection.QueryAsync<OutDoorCounterModel>(
                "ODM_LV_Counter_Get",
                new { job_id = id },
                commandType: CommandType.StoredProcedure);

            if (id == null)
                return data.ToList();

            return data.FirstOrDefault();
        }

        //public async Task<object> GetOutDoorDbCounter(int? id)
        //{
        //    var data = await Connection.QueryAsync<OutDoorCounterModel>(
        //        "ODM_DB_Counter_Get",
        //        new { job_id = id },
        //        commandType: CommandType.StoredProcedure);

        //    if (id == null)
        //        return data.ToList();

        //    return data.FirstOrDefault();
        //}

        public async Task<object> GetOutDoorDbCounter(int? id)
        {
            var data = await Connection.QueryAsync(
                "ODM_DB_Counter_Get",
                new { job_id = id },
                commandType: CommandType.StoredProcedure
            );

            var result = data.ToList();

            return id == null ? result : result.FirstOrDefault();
        }


        public async Task<object> GetOutDoorBusCounter(int? id)
        {
            var data = await Connection.QueryAsync<OutDoorCounterModel>(
                "sp_OutDoor_Bus_Counter_Get",
                new { job_id = id },
                commandType: CommandType.StoredProcedure);

            if (id == null)
                return data.ToList();

            return data.FirstOrDefault();
        }


        public async Task<(int Status, string Message, int MainId)> SaveSBJobAllocationAsync(SBJobAllocationRequest request)
        {
            try
            {
                var dt = new DataTable();
                dt.Columns.Add("financial_year", typeof(string));
                dt.Columns.Add("avak_ref_id", typeof(string));
                dt.Columns.Add("job_no", typeof(string));
                dt.Columns.Add("ro_no", typeof(int));
                dt.Columns.Add("wo_no", typeof(string));
                dt.Columns.Add("wo_date", typeof(DateTime));
                dt.Columns.Add("dpr_job_ref_no", typeof(string));
                dt.Columns.Add("vendor_id", typeof(string));
                dt.Columns.Add("vendor_name", typeof(string));
                dt.Columns.Add("vendor_cate_id", typeof(string));
                dt.Columns.Add("vendor_cate", typeof(string));
                dt.Columns.Add("scroller_board_id", typeof(int));
                dt.Columns.Add("description", typeof(string));
                dt.Columns.Add("rate", typeof(decimal));
                dt.Columns.Add("media_unit_count", typeof(int));
                dt.Columns.Add("no_of_board", typeof(int));
                dt.Columns.Add("area_unit", typeof(int));
                dt.Columns.Add("total_rate", typeof(decimal));
                dt.Columns.Add("start_date", typeof(DateTime));
                dt.Columns.Add("end_date", typeof(DateTime));
                dt.Columns.Add("entry_ip_address", typeof(string));
                dt.Columns.Add("entry_by_user_id", typeof(string));
                dt.Columns.Add("entry_by_username", typeof(string));

                foreach (var d in request.DetailList)
                {
                    dt.Rows.Add(
                        d.FinancialYear,
                        d.AvakRefId,
                        d.JobNo,
                        d.RoNo,
                        d.WoNo,
                        d.WoDate,
                        d.DprJobRefNo,
                        d.VendorId,
                        d.VendorName,
                        d.VendorCateId,
                        d.VendorCate,
                        d.ScrollerBoardId,
                        d.Description,
                        d.Rate,
                        d.MediaUnitCount,
                        d.NoOfBoard,
                        d.AreaUnit,
                        d.TotalRate,
                        d.StartDate,
                        d.EndDate,
                        d.EntryIpAddress,
                        d.EntryByUserId,
                        d.EntryByUsername
                    );
                }

                var p = new DynamicParameters();

                p.Add("@main_id", request.MainId);
                p.Add("@financial_year", request.FinancialYear);
                p.Add("@avak_ref_id", request.AvakRefId);
                p.Add("@job_no", request.JobNo);
                p.Add("@wo_subject", request.WoSubject);
                p.Add("@dpr_job_ref_no", request.DprJobRefNo);
                p.Add("@wo_date", request.WoDate);
                p.Add("@client_cd", request.ClientCd);
                p.Add("@vendor_id", request.VendorId);
                p.Add("@vendor_name", request.VendorName);
                p.Add("@Billing_Client_cd", request.BillingClientCd);
                p.Add("@Billing_office_code", request.BillingOfficeCode);
                p.Add("@client_grp_cd", request.ClientGrpCd);
                p.Add("@od_servicetype_id", request.OdServiceTypeId);
                p.Add("@start_date", request.StartDate);
                p.Add("@end_date", request.EndDate);
                p.Add("@printing_amount", request.PrintingAmount);
                p.Add("@Commision_Percentage", request.CommisionPercentage);
                p.Add("@commission_amount", request.CommissionAmount);
                p.Add("@amount_with_commission", request.AmountWithCommission);
                p.Add("@gst_percentage", request.GstPercentage);
                p.Add("@gst_amount", request.GstAmount);
                p.Add("@toatl_amount", request.ToatlAmount);
                p.Add("@entry_ip_address", request.EntryIpAddress);
                p.Add("@entry_by_user_id", request.EntryByUserId);
                p.Add("@entry_by_username", request.EntryByUsername);

                p.Add("@DetailList", dt.AsTableValuedParameter("dbo.ODM_SBJobAllocation_SubType"));

                var result = await Connection.QueryFirstAsync<(int MainId, decimal TotalArea)>(
                    "sp_ODM_SBJobAllocation_Save",
                    p,
                    commandType: CommandType.StoredProcedure
                );

                return (1, "Saved Successfully", result.MainId);
            }
            catch (Exception ex)
            {
                return (0, ex.Message, 0);
            }
        }

        public async Task<(int Status, string Message, int MainId)> SaveBusJobAllocationAsync(BusJobAllocationRequest request)
        {
            try
            {
                // ======================= SUB LIST =======================
                var dtSub = new DataTable();

                dtSub.Columns.Add("financial_year", typeof(string));
                dtSub.Columns.Add("avak_ref_id", typeof(string));
                dtSub.Columns.Add("job_no", typeof(string));
                dtSub.Columns.Add("wo_date", typeof(DateTime));
                dtSub.Columns.Add("dpr_job_ref_no", typeof(string));
                dtSub.Columns.Add("vendor_id", typeof(string));
                dtSub.Columns.Add("vendor_name", typeof(string));
                dtSub.Columns.Add("vendor_cate_id", typeof(string));
                dtSub.Columns.Add("vendor_cate", typeof(string));
                dtSub.Columns.Add("bus_id", typeof(int));
                dtSub.Columns.Add("description", typeof(string));
                dtSub.Columns.Add("rate_per_sqft", typeof(decimal));
                dtSub.Columns.Add("total_rate", typeof(decimal));
                dtSub.Columns.Add("start_date", typeof(DateTime));
                dtSub.Columns.Add("end_date", typeof(DateTime));
                dtSub.Columns.Add("entry_ip_address", typeof(string));
                dtSub.Columns.Add("entry_by_user_id", typeof(string));
                dtSub.Columns.Add("entry_by_username", typeof(string));

                foreach (var d in request.SubList ?? new List<BusJobSubDto>())
                {
                    dtSub.Rows.Add(
                        d.financial_year,
                        d.avak_ref_id,
                        d.job_no,
                        d.ro_no,
                        d.dpr_job_ref_no,
                        d.vendor_id,
                        d.vendor_name,
                        d.vendor_cate_id,
                        d.vendor_cate,
                        d.bus_id,
                        d.description,
                        d.rate_per_sqft,
                        d.total_rate,
                        d.start_date,
                        d.end_date,
                        d.entry_ip_address,
                        d.entry_by_user_id,
                        d.entry_by_username
                    );
                }

                // ======================= FLEX LIST =======================
                var dtFlex = new DataTable();

                dtFlex.Columns.Add("avak_ref_id", typeof(string));
                dtFlex.Columns.Add("financial_year", typeof(string));
                dtFlex.Columns.Add("agency_id", typeof(string));
                dtFlex.Columns.Add("flex_design_id", typeof(string));
                dtFlex.Columns.Add("flex_subject", typeof(string));
                dtFlex.Columns.Add("flexRate_id", typeof(string));
                dtFlex.Columns.Add("flex_work_text", typeof(string));
                dtFlex.Columns.Add("frequency_text", typeof(string));
                dtFlex.Columns.Add("flex_gsm_text", typeof(string));
                dtFlex.Columns.Add("occupied_from_date", typeof(DateTime));
                dtFlex.Columns.Add("occupied_to_date", typeof(DateTime));
                dtFlex.Columns.Add("size_height", typeof(int));
                dtFlex.Columns.Add("size_width", typeof(int));
                dtFlex.Columns.Add("rate_per_sqft", typeof(decimal));
                dtFlex.Columns.Add("total_area", typeof(decimal));
                dtFlex.Columns.Add("FlexRate", typeof(decimal));
                dtFlex.Columns.Add("cgst_percentage", typeof(decimal));
                dtFlex.Columns.Add("igst_percentage", typeof(decimal));
                dtFlex.Columns.Add("cgst_amount", typeof(decimal));
                dtFlex.Columns.Add("igst_amount", typeof(decimal));
                dtFlex.Columns.Add("FlexTotalRate_incl_tax", typeof(decimal));
                dtFlex.Columns.Add("design_path", typeof(string));
                dtFlex.Columns.Add("remark", typeof(string));
                dtFlex.Columns.Add("current_status", typeof(string));
                dtFlex.Columns.Add("notesheet_status", typeof(string));
                dtFlex.Columns.Add("approve_status", typeof(string));
                dtFlex.Columns.Add("wo_status", typeof(string));
                dtFlex.Columns.Add("delete_status", typeof(string));
                dtFlex.Columns.Add("cancel_status", typeof(string));
                dtFlex.Columns.Add("voucher_no", typeof(string));
                dtFlex.Columns.Add("wo_approve_status", typeof(string));
                dtFlex.Columns.Add("entry_by_user_id", typeof(string));
                dtFlex.Columns.Add("entry_by_username", typeof(string));
                dtFlex.Columns.Add("ip_address", typeof(string));

                foreach (var f in request.FlexList ?? new List<BusFlexDto>())
                {
                    dtFlex.Rows.Add(
                        f.avak_ref_id,
                        f.financial_year,
                        f.agency_id,
                        f.flex_design_id,
                        f.flex_subject,
                        f.flexRate_id,
                        f.flex_work_text,
                        f.frequency_text,
                        f.flex_gsm_text,
                        f.occupied_from_date,
                        f.occupied_to_date,
                        f.size_height,
                        f.size_width,
                        f.rate_per_sqft,
                        f.total_area,
                        f.FlexRate,
                        f.cgst_percentage,
                        f.igst_percentage,
                        f.cgst_amount,
                        f.igst_amount,
                        f.FlexTotalRate_incl_tax,
                        f.design_path,
                        f.remark,
                        f.current_status,
                        f.notesheet_status,
                        f.approve_status,
                        f.wo_status,
                        f.delete_status,
                        f.cancel_status,
                        f.voucher_no,
                        f.wo_approve_status,
                        f.entry_by_user_id,
                        f.entry_by_username,
                        f.ip_address
                    );
                }

                // ======================= PARAMETERS =======================
                var p = new DynamicParameters();

                p.Add("@main_id", request.main_id);
                p.Add("@financial_year", request.financial_year);
                p.Add("@avak_ref_id", request.avak_ref_id);
                p.Add("@job_no", request.job_no);
                p.Add("@wo_subject", request.wo_subject);
                p.Add("@dpr_job_ref_no", request.dpr_job_ref_no);
                p.Add("@wo_date", request.wo_date);
                p.Add("@client_cd", request.client_cd);
                p.Add("@vendor_id", request.vendor_id);
                p.Add("@vendor_name", request.vendor_name);
                p.Add("@Billing_Client_cd", request.Billing_Client_cd);
                p.Add("@Billing_office_code", request.Billing_office_code);
                p.Add("@client_grp_cd", request.client_grp_cd);
                p.Add("@od_servicetype_id", request.od_servicetype_id);
                p.Add("@start_date", request.start_date);
                p.Add("@end_date", request.end_date);
                p.Add("@Commision_Percentage", request.Commision_Percentage);
                p.Add("@commission_amount", request.commission_amount);
                p.Add("@amount_with_commission", request.amount_with_commission);
                p.Add("@gst_percentage", request.gst_percentage);
                p.Add("@gst_amount", request.gst_amount);
                p.Add("@toatl_amount", request.toatl_amount);
                p.Add("@entry_ip_address", request.entry_ip_address);
                p.Add("@entry_by_user_id", request.entry_by_user_id);
                p.Add("@entry_by_username", request.entry_by_username);

                p.Add("@SubList", dtSub.AsTableValuedParameter("dbo.ODM_Bus_JobAllocation_SubType"));
                p.Add("@FlexList", dtFlex.AsTableValuedParameter("dbo.Bus_FlexAllocationType"));

                // ======================= EXEC =======================
                var result = await Connection.QueryFirstAsync<(int main_id, string wo_no)>(
                    "sp_ODM_Bus_JobAllocation_Save",
                    p,
                    commandType: CommandType.StoredProcedure
                );

                return (1, "Saved Successfully", result.main_id);
            }
            catch (Exception ex)
            {
                return (0, ex.Message, 0);
            }
        }


        //public async Task<int> SaveLvJobAllocationDetails(JobAllocationSaveRequest request)
        //{
        //    var tvp = new DataTable();
        //    tvp.Columns.Add("VendorId", typeof(string));
        //    tvp.Columns.Add("VendorName", typeof(string));
        //    tvp.Columns.Add("VendorCateId", typeof(string));
        //    tvp.Columns.Add("VendorCate", typeof(string));
        //    tvp.Columns.Add("LedVehicleId", typeof(int));
        //    tvp.Columns.Add("Description", typeof(string));
        //    tvp.Columns.Add("Rate", typeof(decimal));
        //    tvp.Columns.Add("NoOfVehicle", typeof(int));
        //    tvp.Columns.Add("NoOfProgramme", typeof(int));
        //    tvp.Columns.Add("TotalRate", typeof(decimal));
        //    tvp.Columns.Add("StartDate", typeof(DateTime));
        //    tvp.Columns.Add("EndDate", typeof(DateTime));

        //    foreach (var item in request.Details)
        //    {
        //        tvp.Rows.Add(
        //            item.VendorId,
        //            item.VendorName,
        //            item.VendorCateId ?? "NA",
        //            item.VendorCate ?? "NA",
        //            item.LedVehicleId,
        //            item.Description,
        //            item.Rate,
        //            item.NoOfVehicle,
        //            item.NoOfProgramme,
        //            item.TotalRate,
        //            item.StartDate,
        //            item.EndDate
        //        );
        //    }

        //    var parameters = new DynamicParameters();
        //    parameters.Add("@financial_year", request.FinancialYear);
        //    parameters.Add("@avak_ref_id", request.AvakRefId);
        //    parameters.Add("@job_no", request.JobNo);
        //    parameters.Add("@dpr_job_ref_no", request.DprJobRefNo);
        //    parameters.Add("@wo_date", request.WoDate);
        //    parameters.Add("@entry_ip_address", request.EntryIpAddress);
        //    parameters.Add("@entry_by_user_id", request.EntryByUserId);
        //    parameters.Add("@entry_by_username", request.EntryByUsername);
        //    parameters.Add("@DetailList", tvp.AsTableValuedParameter("dbo.ODM_LV_JobAllocation_SubType"));

        //    var result = await Connection.ExecuteScalarAsync<int>(
        //        "sp_ODM_LV_JobAllocation_Details_Save",
        //        parameters,
        //        commandType: CommandType.StoredProcedure
        //    );

        //    return result;
        //}



        public async Task<dynamic> SaveLvJobAllocationDetails(JobAllocationSaveRequest request)
{
    var tvp = new DataTable();

    tvp.Columns.Add("VendorId", typeof(string));
    tvp.Columns.Add("VendorName", typeof(string));
    tvp.Columns.Add("ro_no", typeof(int));
    tvp.Columns.Add("allocation_id", typeof(int));
    tvp.Columns.Add("VendorCateId", typeof(string));
    tvp.Columns.Add("VendorCate", typeof(string));
    tvp.Columns.Add("LedVehicleId", typeof(int));
    tvp.Columns.Add("Description", typeof(string));
    tvp.Columns.Add("Rate", typeof(decimal));
    tvp.Columns.Add("NoOfVehicle", typeof(int));
    tvp.Columns.Add("NoOfProgramme", typeof(int));
    tvp.Columns.Add("TotalRate", typeof(decimal));
    tvp.Columns.Add("StartDate", typeof(DateTime));
    tvp.Columns.Add("EndDate", typeof(DateTime));
    

    foreach (var item in request.Details) 
    {
        tvp.Rows.Add(
            item.VendorId,
            item.VendorName,
            0,
            0,
            item.VendorCateId ?? "NA",
            item.VendorCate ?? "NA",
            item.LedVehicleId,
            item.Description,
            item.Rate,
            item.NoOfVehicle,
            item.NoOfProgramme,
            item.TotalRate,
            item.StartDate,
            item.EndDate
            
        );
    }

    var parameters = new DynamicParameters();

    parameters.Add("@financial_year", request.FinancialYear);
    parameters.Add("@avak_ref_id", request.AvakRefId);
    parameters.Add("@job_no", request.JobNo);
    parameters.Add("@dpr_job_ref_no", request.DprJobRefNo);
    parameters.Add("@wo_date", request.WoDate);

    parameters.Add("@wo_subject", request.WoSubject);
    parameters.Add("@client_cd", request.ClientCd);
    parameters.Add("@rate_type", request.rate_type);
    parameters.Add("@duration", request.duration);
    parameters.Add("@Billing_Client_cd", request.BillingClientCd);
    parameters.Add("@Billing_office_code", request.BillingOfficeCode);
    parameters.Add("@client_grp_cd", request.ClientGrpCd);
    parameters.Add("@od_servicetype_id", request.OdServicetypeId);

    parameters.Add("@start_date", request.StartDate);
    parameters.Add("@end_date", request.EndDate);

    parameters.Add("@Commision_Percentage", request.CommisionPercentage);
    parameters.Add("@cgst_percentage", request.cgst_percentage);
    parameters.Add("@sgst_percentage", request.sgst_percentage);

    parameters.Add("@entry_ip_address", request.EntryIpAddress);
    parameters.Add("@entry_by_user_id", request.EntryByUserId);
    parameters.Add("@entry_by_username", request.EntryByUsername);

    parameters.Add("@DetailList", tvp.AsTableValuedParameter("dbo.ODM_LV_JobAllocation_SubType"));

    var result = await Connection.ExecuteScalarAsync<dynamic>(
        "ODM_LV_JobAllocation_Details_Save",
        parameters,
        commandType: CommandType.StoredProcedure
    );

    return result;
}

        public async Task<int> SaveDbJobAllocationDetails(JobAllocationDbSaveRequest request)
        {
            var tvp = new DataTable();
            tvp.Columns.Add("VendorId", typeof(string));
            tvp.Columns.Add("VendorName", typeof(string));
            tvp.Columns.Add("VendorCateId", typeof(string));
            tvp.Columns.Add("VendorCate", typeof(string));

            tvp.Columns.Add("DisplayBoardId", typeof(int));           // ← changed from LedVehicleId

            tvp.Columns.Add("Description", typeof(string));
            tvp.Columns.Add("Rate", typeof(decimal));
            tvp.Columns.Add("MediaUnitCount", typeof(int));
            tvp.Columns.Add("NoOfSpot", typeof(int));
            tvp.Columns.Add("TotalRate", typeof(decimal));
            tvp.Columns.Add("StartDate", typeof(DateTime));
            tvp.Columns.Add("EndDate", typeof(DateTime));
            tvp.Columns.Add("IsPostRo", typeof(string));

            foreach (var item in request.Details)
            {
                tvp.Rows.Add(
                    item.VendorId,
                    item.VendorName,
                    item.VendorCateId ?? "NA",
                    item.VendorCate ?? "NA",

                    item.DisplayBoardId,           // ← this is the only real change

                    item.Description,
                    item.Rate,
                    item.MediaUnitCount,
                    item.NoOfSpot,
                    item.TotalRate,
                    item.StartDate,
                    item.EndDate,
                    item.IsPostRo ?? "N"
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", request.FinancialYear);
            parameters.Add("@avak_ref_id", request.AvakRefId);
            parameters.Add("@job_no", request.JobNo);
            parameters.Add("@wo_date", request.WoDate);
            parameters.Add("@dpr_job_ref_no", request.DprJobRefNo);
            parameters.Add("@entry_ip_address", request.EntryIpAddress);
            parameters.Add("@entry_by_user_id", request.EntryByUserId);
            parameters.Add("@entry_by_username", request.EntryByUsername);
            parameters.Add("@DetailList", tvp.AsTableValuedParameter("dbo.ODM_DB_JobAllocation_SubType"));

            var result = await Connection.ExecuteScalarAsync<int>(
                "sp_ODM_DB_JobAllocation_Sub_Save",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<int> AllocateLvJob(JobAllocationAllocateRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", request.FinancialYear);
            parameters.Add("@avak_ref_id", request.AvakRefId);
            parameters.Add("@job_no", request.JobNo);
            parameters.Add("@wo_subject", request.WoSubject);
            parameters.Add("@client_cd", request.ClientCd);
            parameters.Add("@Billing_Client_cd", request.BillingClientCd);
            parameters.Add("@Billing_office_code", request.BillingOfficeCode);
            parameters.Add("@client_grp_cd", request.ClientGrpCd);
            parameters.Add("@od_servicetype_id", request.OdServiceTypeId);
            parameters.Add("@start_date", request.StartDate);
            parameters.Add("@end_date", request.EndDate);
            parameters.Add("@Commision_Percentage", request.CommissionPercentage);
            parameters.Add("@gst_percentage", request.GstPercentage);
            parameters.Add("@entry_ip_address", request.EntryIpAddress);
            parameters.Add("@entry_by_user_id", request.EntryByUserId);
            parameters.Add("@entry_by_username", request.EntryByUsername);

            var result = await Connection.ExecuteScalarAsync<int>(
                "sp_ODM_LV_JobAllocation_Allocate",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<int> AllocateDbJob(JobAllocationAllocateRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", request.FinancialYear);
            parameters.Add("@avak_ref_id", request.AvakRefId);
            parameters.Add("@job_no", request.JobNo);
            parameters.Add("@wo_subject", request.WoSubject);
            parameters.Add("@client_cd", request.ClientCd);
            parameters.Add("@Billing_Client_cd", request.BillingClientCd);
            parameters.Add("@Billing_office_code", request.BillingOfficeCode);
            parameters.Add("@client_grp_cd", request.ClientGrpCd);
            parameters.Add("@od_servicetype_id", request.OdServiceTypeId);
            parameters.Add("@start_date", request.StartDate);
            parameters.Add("@end_date", request.EndDate);
            parameters.Add("@Commision_Percentage", request.CommissionPercentage);
            parameters.Add("@gst_percentage", request.GstPercentage);
            parameters.Add("@entry_ip_address", request.EntryIpAddress);
            parameters.Add("@entry_by_user_id", request.EntryByUserId);
            parameters.Add("@entry_by_username", request.EntryByUsername);

            var result = await Connection.ExecuteScalarAsync<int>(
                "sp_ODM_DB_JobAllocation_Wo",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }




        public async Task<(IEnumerable<dynamic> Records, dynamic Totals)> GetSubRecordsWithTotals(
    string financialYear = null,
    string avakRefId = null,
    string jobNo = null,
    string vendorId = null)
        {
            var parameters = new
            {
                financial_year = financialYear,
                avak_ref_id = avakRefId,
                job_no = jobNo,
                vendor_id = vendorId
            };

            using var multi = await Connection.QueryMultipleAsync(
                "sp_ODM_LV_JobAllocation_Sub_GetWithTotals",
                parameters,
                commandType: CommandType.StoredProcedure);

            var records = await multi.ReadAsync<dynamic>();
            var totals = await multi.ReadSingleOrDefaultAsync<dynamic>();

            return (records, totals);
        }

        public async Task<IEnumerable<dynamic>> GetHordingDurationByType(string? type)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@type", type);

            var result = await Connection.QueryAsync(
                "sp_GetHordingDurationByType",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }


        public async Task<IEnumerable<dynamic>> GetHoardingAvailability(HoardingAvailabilityRequest request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@agencyID", request.AgencyID);
            parameters.Add("@duration_type", request.DurationType);
            parameters.Add("@duration_id", request.DurationId);
            parameters.Add("@VehicleId", request.VehicleId);
            parameters.Add("@work_cd", request.work_cd);
            parameters.Add("@FromDate ", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);

            var result = await Connection.QueryAsync(
                "ODM_LV_SelectAllListAvailibility_BetweenDate",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<(IEnumerable<dynamic> Records, dynamic Totals)> GetDBSubRecordsWithTotals(
   string financialYear = null,
   string avakRefId = null,
   string jobNo = null,
   string vendorId = null)
        {
            var parameters = new
            {
                financial_year = financialYear,
                avak_ref_id = avakRefId,
                job_no = jobNo,
                vendor_id = vendorId
            };

            using var multi = await Connection.QueryMultipleAsync(
                "sp_ODM_DB_JobAllocation_Sub_GetWithTotals",
                parameters,
                commandType: CommandType.StoredProcedure);

            var records = await multi.ReadAsync<dynamic>();
            var totals = await multi.ReadSingleOrDefaultAsync<dynamic>();

            return (records, totals);
        }
        public async Task<NotesheetProcessSummary> ProcessNotesheetPhase(
           string financialYear,
           string avakRefId,
           string jobNo,
           string notesheetByUserId,
           string notesheetByUsername,
           string notesheetByIp,
           List<JobAllocationSubDetail> details)
        {
            // Prepare TVP from incoming list
            var tvp = new DataTable();
            tvp.Columns.Add("vendor_id", typeof(string));
            tvp.Columns.Add("vendor_name", typeof(string));
            tvp.Columns.Add("vendor_cate_id", typeof(string));
            tvp.Columns.Add("vendor_cate", typeof(string));
            tvp.Columns.Add("led_vehicle_id", typeof(int));
            tvp.Columns.Add("description", typeof(string));
            tvp.Columns.Add("rate", typeof(decimal));
            tvp.Columns.Add("no_of_vehicle", typeof(int));
            tvp.Columns.Add("no_of_programme", typeof(int));
            tvp.Columns.Add("total_rate", typeof(decimal));
            tvp.Columns.Add("start_date", typeof(DateTime));
            tvp.Columns.Add("end_date", typeof(DateTime));
            // Add more columns if your TVP type has them

            foreach (var d in details ?? new List<JobAllocationSubDetail>())
            {
                tvp.Rows.Add(
                    d.VendorId,
                    d.VendorName,
                    d.VendorCateId ?? "NA",
                    d.VendorCate ?? "NA",
                    d.LedVehicleId,
                    d.Description,
                    d.Rate,
                    d.NoOfVehicle,
                    d.NoOfProgramme,
                    d.TotalRate,
                    d.StartDate,
                    d.EndDate
                // ... map other fields
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", financialYear);
            parameters.Add("@avak_ref_id", avakRefId);
            parameters.Add("@job_no", jobNo);
            parameters.Add("@notesheet_by_user_id", notesheetByUserId);
            parameters.Add("@notesheet_by_username", notesheetByUsername);
            parameters.Add("@notesheet_by_ip", notesheetByIp);
            parameters.Add("@NewDetailList", tvp.AsTableValuedParameter("dbo.ODM_LV_JobAllocation_SubType"));

            // Execute and read the summary row
            var summary = await Connection.QuerySingleAsync<NotesheetProcessSummary>(
                "sp_ODM_LV_JobAllocation_Notesheet_Process",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return summary;
        }


        public async Task<NotesheetProcessSummary> ProcessDbNotesheetPhase(
    string financialYear,
    string avakRefId,
    string jobNo,
    string notesheetByUserId,
    string notesheetByUsername,
    string notesheetByIp,
    List<JobAllocationDbSubDetail> details)
        {
            // Prepare TVP from incoming list
            var tvp = new DataTable();
            tvp.Columns.Add("vendor_id", typeof(string));
            tvp.Columns.Add("vendor_name", typeof(string));
            tvp.Columns.Add("vendor_cate_id", typeof(string));
            tvp.Columns.Add("vendor_cate", typeof(string));

            tvp.Columns.Add("display_board_id", typeof(int));           // ← changed from led_vehicle_id

            tvp.Columns.Add("description", typeof(string));
            tvp.Columns.Add("rate", typeof(decimal));
            tvp.Columns.Add("media_unit_count", typeof(int));
            tvp.Columns.Add("no_of_spot", typeof(int));
            tvp.Columns.Add("total_rate", typeof(decimal));
            tvp.Columns.Add("start_date", typeof(DateTime));
            tvp.Columns.Add("end_date", typeof(DateTime));
            tvp.Columns.Add("is_post_ro", typeof(string));

            foreach (var d in details ?? new List<JobAllocationDbSubDetail>())
            {
                tvp.Rows.Add(
                    d.VendorId,
                    d.VendorName,
                    d.VendorCateId ?? "NA",
                    d.VendorCate ?? "NA",

                    d.DisplayBoardId,           // ← key change

                    d.Description,
                    d.Rate,
                    d.MediaUnitCount,
                    d.NoOfSpot,
                    d.TotalRate,
                    d.StartDate,
                    d.EndDate,
                    d.IsPostRo ?? "N"
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", financialYear);
            parameters.Add("@avak_ref_id", avakRefId);
            parameters.Add("@job_no", jobNo);
            parameters.Add("@notesheet_by_user_id", notesheetByUserId);
            parameters.Add("@notesheet_by_username", notesheetByUsername ?? "System");
            parameters.Add("@notesheet_by_ip", notesheetByIp);
            parameters.Add("@NewDetailList", tvp.AsTableValuedParameter("dbo.ODM_DB_JobAllocation_SubType"));

            // Execute and read the summary row
            var summary = await Connection.QuerySingleAsync<NotesheetProcessSummary>(
                "sp_ODM_DB_JobAllocation_Notesheet_Process",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return summary;
        }

        public async Task<ApproveLedVehicleResponse> ApproveNotesheetAsync(ApproveLedVehicleRequest request)
        {
           // var connectionString = _configuration.GetConnectionString("DefaultConnection");

            //using var connection = new SqlConnection(connectionString);

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@financial_year", request.FinancialYear);
                parameters.Add("@avak_ref_id", request.AvakRefId);
                parameters.Add("@job_no", request.JobNo);
                parameters.Add("@approval_action", request.ApprovalAction);
                parameters.Add("@approved_by_user_id", request.ApprovedByUserId);
                parameters.Add("@approved_by_username", request.ApprovedByUsername);
                parameters.Add("@approved_by_ip", request.ApprovedByIp);

                var result = await Connection.QueryFirstOrDefaultAsync<ApproveLedVehicleResponse>(
                    "sp_ODM_LV_JobAllocation_Approve",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                if (result == null)
                {
                    throw new Exception("No result returned from stored procedure.");
                }

                //_logger.LogInformation(
                //    "Notesheet approval processed: Job {JobNo}, Action {Action}, Records {Count}",
                //    request.JobNo, result.ActionPerformed, result.RecordsUpdated);

                return result;
            }
            catch (SqlException ex)
            {
                //_logger.LogError(ex, "SQL error while approving notesheet for job {JobNo}", request.JobNo);
                throw;
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Unexpected error approving notesheet for job {JobNo}", request.JobNo);
                throw;
            }
        }


        public async Task<ApproveDBResponse> ApproveDBNotesheetAsync(ApproveDBRequest request)
        {
            // var connectionString = _configuration.GetConnectionString("DefaultConnection");

            //using var connection = new SqlConnection(connectionString);

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@financial_year", request.FinancialYear);
                parameters.Add("@avak_ref_id", request.AvakRefId);
                parameters.Add("@job_no", request.JobNo);
                parameters.Add("@approval_action", request.ApprovalAction);
                parameters.Add("@approved_by_user_id", request.ApprovedByUserId);
                parameters.Add("@approved_by_username", request.ApprovedByUsername);
                parameters.Add("@approved_by_ip", request.ApprovedByIp);

                var result = await Connection.QueryFirstOrDefaultAsync<ApproveDBResponse>(
                    "sp_ODM_DB_JobAllocation_Approve",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                if (result == null)
                {
                    throw new Exception("No result returned from stored procedure.");
                }

                //_logger.LogInformation(
                //    "Notesheet approval processed: Job {JobNo}, Action {Action}, Records {Count}",
                //    request.JobNo, result.ActionPerformed, result.RecordsUpdated);

                return result;
            }
            catch (SqlException ex)
            {
                //_logger.LogError(ex, "SQL error while approving notesheet for job {JobNo}", request.JobNo);
                throw;
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Unexpected error approving notesheet for job {JobNo}", request.JobNo);
                throw;
            }
        }

        public async Task<int> ForwardAsync(ODMForwardRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@avak_ref_id_list", request.avak_ref_id_list);
            param.Add("@job_id_list", request.job_id_list);
            param.Add("@forward_to", request.forward_to);
            param.Add("@forward_to_type_cd", request.forward_to_type_cd);
            param.Add("@forward_date", request.forward_date);
            param.Add("@forward_time", request.forward_time);
            param.Add("@action_cd", request.action_cd);
            param.Add("@status_reason_cd", request.status_reason_cd);
            param.Add("@financial_year", request.financial_year);
            param.Add("@forward_by_section_cd", request.forward_by_section_cd);
            param.Add("@forward_to_section_cd", request.forward_to_section_cd);
            param.Add("@action_taken_by", request.action_taken_by);
            param.Add("@action_taken_by_type_cd", request.action_taken_by_type_cd);
            param.Add("@remark", request.remark);
            param.Add("@ip_address", "");

            //param.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result=await Connection.ExecuteScalarAsync<int>(
                "ODM_LV_Forward",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<int> AllocateVendorAsync(AllocateVendorRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_id", request.job_id);
            param.Add("@action_cd", request.action_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@status_reason_cd", request.status_reason_cd);
            param.Add("@forward_date", request.forward_date);
            param.Add("@forward_time", request.forward_time);
            param.Add("@who_done", request.who_done);
            param.Add("@financial_year", request.financial_year);
            param.Add("@action_done_fully", request.action_done_fully);
            param.Add("@action_by_section_cd", request.action_by_section_cd);
            param.Add("@action_taken_by", request.action_taken_by);
            param.Add("@action_taken_by_type_cd", request.action_taken_by_type_cd);
            param.Add("@remark", request.remark);
            param.Add("@ip_address", "");

            param.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await Connection.ExecuteAsync(
                "ODM_LV_AllocateVendor",
                param,
                commandType: CommandType.StoredProcedure
            );

            return param.Get<int>("@returnval");
        }


        public async Task<int> AllocateDBVendorAsync(AllocateDBVendorRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_id", request.job_id);
            param.Add("@action_cd", request.action_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@status_reason_cd", request.status_reason_cd);
            param.Add("@forward_date", request.forward_date);
            param.Add("@forward_time", request.forward_time);
            param.Add("@who_done", request.who_done);
            param.Add("@financial_year", request.financial_year);
            param.Add("@action_done_fully", request.action_done_fully);
            param.Add("@action_by_section_cd", request.action_by_section_cd);
            param.Add("@action_taken_by", request.action_taken_by);
            param.Add("@action_taken_by_type_cd", request.action_taken_by_type_cd);
            param.Add("@remark", request.remark);
            param.Add("@ip_address", "");

            param.Add("@returnval", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await Connection.ExecuteAsync(
                "ODM_DB_AllocateVendor",
                param,
                commandType: CommandType.StoredProcedure
            );

            return param.Get<int>("@returnval");
        }

        public async Task<JobAllocationApproveResponse> ApproveJobAllocation(JobAllocationApproveRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@financial_year", request.financial_year);
            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_no", request.job_no);
            param.Add("@ro_no_list", request.ro_no_list);

            param.Add("@approval_action", request.approval_action);
            param.Add("@approved_by_user_id", request.approved_by_user_id);
            param.Add("@approved_by_username", request.approved_by_username);
            param.Add("@approved_by_ip", request.approved_by_ip);

            param.Add("@action_cd", request.action_cd);
            param.Add("@status_reason_cd", request.status_reason_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@remark", request.remark);

            param.Add("@approved_by_type_cd", request.approved_by_type_cd);
            param.Add("@approved_by_section_cd", request.approved_by_section_cd);

            var result = await Connection.QueryFirstOrDefaultAsync<JobAllocationApproveResponse>(
                "ODM_LV_JobAllocation_Approve",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<JobAllocationApproveResponse> ApproveDBJobAllocation(DBJobAllocationApproveRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@financial_year", request.financial_year);
            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_no", request.job_no);
            param.Add("@ro_no_list", request.ro_no_list);

            param.Add("@approval_action", request.approval_action);
            param.Add("@approved_by_user_id", request.approved_by_user_id);
            param.Add("@approved_by_username", request.approved_by_username);
            param.Add("@approved_by_ip", request.approved_by_ip);

            param.Add("@action_cd", request.action_cd);
            param.Add("@status_reason_cd", request.status_reason_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@remark", request.remark);

            param.Add("@approved_by_type_cd", request.approved_by_type_cd);
            param.Add("@approved_by_section_cd", request.approved_by_section_cd);

            var result = await Connection.QueryFirstOrDefaultAsync<JobAllocationApproveResponse>(
                "ODM_DB_JobAllocation_Approve",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        private DataTable GetSubTable(List<JobAllocationSubModel> list)
        {
            var table = new DataTable();

            table.Columns.Add("vendor_id", typeof(string));
            table.Columns.Add("vendor_name", typeof(string));
            table.Columns.Add("ro_no", typeof(int));
            table.Columns.Add("allocation_id", typeof(int));
            table.Columns.Add("vendor_cate_id", typeof(string));
            table.Columns.Add("vendor_cate", typeof(string));
            table.Columns.Add("led_vehicle_id", typeof(string));
            table.Columns.Add("description", typeof(string));

            table.Columns.Add("rate", typeof(decimal));
            table.Columns.Add("no_of_vehicle", typeof(int));
            table.Columns.Add("no_of_programme", typeof(int));
            table.Columns.Add("total_rate", typeof(decimal));

            table.Columns.Add("start_date", typeof(DateTime));
            table.Columns.Add("end_date", typeof(DateTime));

            foreach (var item in list)
            {
                table.Rows.Add(
                    item.vendor_id,
                    item.vendor_name,
                    0,
                    0,
                    item.vendor_cate_id,
                    item.vendor_cate,
                    item.led_vehicle_id,
                    item.description,
                    item.rate,
                    item.no_of_vehicle,
                    item.no_of_programme,
                    item.total_rate,
                    item.start_date,
                    item.end_date
                );
            }

            return table;
        }

        private DataTable GetDBSubTable(List<ODMDBJobAllocationSubModel> list)
        {
            var table = new DataTable();

            table.Columns.Add("vendor_id", typeof(string));
            table.Columns.Add("vendor_name", typeof(string));
            table.Columns.Add("vendor_cate_id", typeof(string));
            table.Columns.Add("vendor_cate", typeof(string));
            table.Columns.Add("display_board_id", typeof(string));
            table.Columns.Add("description", typeof(string));

            table.Columns.Add("rate", typeof(decimal));
            table.Columns.Add("media_unit_count", typeof(int));
            table.Columns.Add("no_of_spot", typeof(int));
            table.Columns.Add("total_rate", typeof(decimal));

            table.Columns.Add("start_date", typeof(DateTime));
            table.Columns.Add("end_date", typeof(DateTime));

            foreach (var item in list)
            {
                table.Rows.Add(
                    item.vendor_id,
                    item.vendor_name,
                    item.vendor_cate_id,
                    item.vendor_cate,
                    item.display_board_id,
                    item.description,
                    item.rate,
                    item.media_unit_count,
                    item.no_of_spot,
                    item.total_rate,
                    item.start_date,
                    item.end_date
                );
            }

            return table;
        }
        public async Task<object> ProcessNotesheet(JobAllocationNotesheetRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@financial_year", request.financial_year);
            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_no", request.job_no);

            param.Add("@notesheet_by_user_id", request.notesheet_by_user_id);
            param.Add("@notesheet_by_username", request.notesheet_by_username);
            param.Add("@notesheet_by_ip", request.notesheet_by_ip);

            param.Add("@action_done_fully", request.action_done_fully);
            param.Add("@action_cd", request.action_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@status_reason_cd", request.status_reason_cd);

            param.Add("@notesheet_by_section_cd", request.notesheet_by_section_cd);
            param.Add("@notesheet_by_type_cd", request.notesheet_by_type_cd);

            param.Add("@remark", request.remark);

            var table = GetSubTable(request.NewDetailList);

            param.Add("@NewDetailList",
                table.AsTableValuedParameter("dbo.ODM_LV_JobAllocation_SubType"));

            var result = await Connection.QueryFirstOrDefaultAsync(
                "ODM_LV_JobAllocation_Notesheet_Process",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<object> ProcessDBNotesheet(DBJobAllocationNotesheetRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@financial_year", request.financial_year);
            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_no", request.job_no);

            param.Add("@notesheet_by_user_id", request.notesheet_by_user_id);
            param.Add("@notesheet_by_username", request.notesheet_by_username);
            param.Add("@notesheet_by_ip", request.notesheet_by_ip);

            param.Add("@action_done_fully", request.action_done_fully);
            param.Add("@action_cd", request.action_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@status_reason_cd", request.status_reason_cd);

            param.Add("@notesheet_by_section_cd", request.notesheet_by_section_cd);
            param.Add("@notesheet_by_type_cd", request.notesheet_by_type_cd);

            param.Add("@remark", request.remark);

            var table = GetDBSubTable(request.NewDetailList);

            param.Add("@NewDetailList",
                table.AsTableValuedParameter("dbo.ODM_DB_JobAllocation_SubType"));

            var result = await Connection.QueryFirstOrDefaultAsync(
                "ODM_DB_JobAllocation_Notesheet_Process",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<GenerateROResponse> GenerateROAsync(GenerateRORequest request)
        {
            var param = new DynamicParameters();

            param.Add("@financial_year", request.financial_year);
            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_no", request.job_no);

            param.Add("@wo_subject", request.wo_subject);

            param.Add("@client_cd", request.client_cd);
            param.Add("@Billing_Client_cd", request.Billing_Client_cd);
            param.Add("@Billing_office_code", request.Billing_office_code);
            param.Add("@client_grp_cd", request.client_grp_cd);

            param.Add("@od_servicetype_id", request.od_servicetype_id);

            param.Add("@start_date", request.start_date);
            param.Add("@end_date", request.end_date);

            param.Add("@Commision_Percentage", request.Commision_Percentage);

            param.Add("@gst_percentage", request.gst_percentage);

            param.Add("@entry_ip_address", request.entry_ip_address);
            param.Add("@entry_by_user_id", request.entry_by_user_id);
            param.Add("@entry_by_username", request.entry_by_username);

            param.Add("@ro_no_list", request.ro_no_list);

            param.Add("@action_cd", request.action_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@status_reason_cd", request.status_reason_cd);

            param.Add("@remark", request.remark);

            param.Add("@entry_by_section_cd", request.entry_by_section_cd);
            param.Add("@entry_by_type_cd", request.entry_by_type_cd);

            var result = await Connection.QueryFirstOrDefaultAsync<GenerateROResponse>(
                "ODM_LV_GenerateRO",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<GenerateROResponse> GenerateDBROAsync(GenerateDBRORequest request)
        {
            var param = new DynamicParameters();

            param.Add("@financial_year", request.financial_year);
            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_no", request.job_no);

            param.Add("@wo_subject", request.wo_subject);

            param.Add("@client_cd", request.client_cd);
            param.Add("@Billing_Client_cd", request.Billing_Client_cd);
            param.Add("@Billing_office_code", request.Billing_office_code);
            param.Add("@client_grp_cd", request.client_grp_cd);

            param.Add("@od_servicetype_id", request.od_servicetype_id);

            param.Add("@start_date", request.start_date);
            param.Add("@end_date", request.end_date);

            param.Add("@Commision_Percentage", request.Commision_Percentage);

            param.Add("@gst_percentage", request.gst_percentage);

            param.Add("@entry_ip_address", request.entry_ip_address);
            param.Add("@entry_by_user_id", request.entry_by_user_id);
            param.Add("@entry_by_username", request.entry_by_username);

            param.Add("@ro_no_list", request.ro_no_list);

            param.Add("@action_cd", request.action_cd);
            param.Add("@action_name", request.action_name);
            param.Add("@status_reason_cd", request.status_reason_cd);

            param.Add("@remark", request.remark);

            param.Add("@entry_by_section_cd", request.entry_by_section_cd);
            param.Add("@entry_by_type_cd", request.entry_by_type_cd);

            var result = await Connection.QueryFirstOrDefaultAsync<GenerateROResponse>(
                "ODM_DB_GenerateRO",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<IEnumerable<dynamic>> GetCounterFiles(string financial_year, string job_no)
        {


            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", financial_year);
            parameters.Add("@job_no", job_no);

            var result = await Connection.QueryAsync(
                "Get_ODM_LV_FileDownload",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<IEnumerable<dynamic>> GetDBCounterFiles(string financial_year, string job_no)
        {


            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", financial_year);
            parameters.Add("@job_no", job_no);

            var result = await Connection.QueryAsync(
                "Get_ODM_DB_FileDownload",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }

        private DataTable CreateDetailTable(List<ODMDBJobAllocationSubModel> list)
        {
            var dt = new DataTable();

            dt.Columns.Add("vendor_id", typeof(string));
            dt.Columns.Add("vendor_name", typeof(string));
            dt.Columns.Add("ro_no", typeof(int));
            dt.Columns.Add("allocation_id", typeof(int));
            dt.Columns.Add("vendor_cate_id", typeof(string));
            dt.Columns.Add("vendor_cate", typeof(string));
            dt.Columns.Add("display_board_id", typeof(int));
            dt.Columns.Add("description", typeof(string));
            dt.Columns.Add("rate", typeof(decimal));
            dt.Columns.Add("media_unit_count", typeof(int));
            dt.Columns.Add("no_of_spot", typeof(int));
            dt.Columns.Add("total_rate", typeof(decimal));
            dt.Columns.Add("start_date", typeof(DateTime));
            dt.Columns.Add("end_date", typeof(DateTime));

            foreach (var item in list)
            {
                dt.Rows.Add(
                    item.vendor_id,
                    item.vendor_name,
                    0,
                    0,
                    item.vendor_cate_id,
                    item.vendor_cate,
                    item.display_board_id,
                    item.description,
                    item.rate,
                    item.media_unit_count,
                    item.no_of_spot,
                    item.total_rate,
                    item.start_date,
                    item.end_date
                );
            }

            return dt;
        }
        public async Task<object> SaveDBJobAllocationAsync(ODMDBJobAllocationRequest request)
        {
            var param = new DynamicParameters();

            param.Add("@financial_year", request.financial_year);
            param.Add("@avak_ref_id", request.avak_ref_id);
            param.Add("@job_no", request.job_no);
            param.Add("@dpr_job_ref_no", request.dpr_job_ref_no);
            param.Add("@wo_date", request.wo_date);

            param.Add("@wo_subject", request.wo_subject);
            param.Add("@client_cd", request.client_cd);
            param.Add("@Billing_Client_cd", request.Billing_Client_cd);
            param.Add("@Billing_office_code", request.Billing_office_code);
            param.Add("@client_grp_cd", request.client_grp_cd);
            param.Add("@od_servicetype_id", request.od_servicetype_id);
            param.Add("@start_date", request.start_date);
            param.Add("@end_date", request.end_date);
            param.Add("@Commision_Percentage", request.Commision_Percentage);
            param.Add("@gst_percentage", request.gst_percentage);

            param.Add("@entry_ip_address", request.entry_ip_address);
            param.Add("@entry_by_user_id", request.entry_by_user_id);
            param.Add("@entry_by_username", request.entry_by_username);

            // TVP
            var dt = CreateDetailTable(request.DetailList);

            param.Add("@DetailList", dt.AsTableValuedParameter("dbo.ODM_DB_JobAllocation_SubType"));

            var result = await Connection.QueryFirstOrDefaultAsync(
                "ODM_DB_JobAllocation_Details_Save",
                param,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<int> ForwardODMDbAsync(ODMDbForwardRequest request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@avak_ref_id_list", request.avak_ref_id_list);
            parameters.Add("@job_id_list", request.job_id_list);
            parameters.Add("@forward_to", request.forward_to);
            parameters.Add("@forward_to_type_cd", request.forward_to_type_cd);
            parameters.Add("@forward_date", request.forward_date);
            parameters.Add("@forward_time", request.forward_time);
            parameters.Add("@action_cd", request.action_cd);
            parameters.Add("@status_reason_cd", request.status_reason_cd);
            parameters.Add("@financial_year", request.financial_year);
            parameters.Add("@forward_by_section_cd", request.forward_by_section_cd);
            parameters.Add("@forward_to_section_cd", request.forward_to_section_cd);
            parameters.Add("@action_taken_by", request.action_taken_by);
            parameters.Add("@action_taken_by_type_cd", request.action_taken_by_type_cd);
            parameters.Add("@remark", request.remark);
            parameters.Add("@ip_address", request.ip_address);

            var result = await Connection.QueryFirstOrDefaultAsync<int>(
                "ODM_DB_Forward",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<dynamic> GetRateParameters(ODM_LV_RateParameterRequest request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@tender_cate_cd", request.tender_cate_cd);
            parameters.Add("@tender_type_id", request.tender_type_id);
            parameters.Add("@tender_id", request.tender_id);
            parameters.Add("@work_type_id", request.work_type_id);
            parameters.Add("@work_detail_id", request.work_detail_id);
            parameters.Add("@param", request.param);
            parameters.Add("@search_param", request.search_param);

            // NEW PARAMETERS
            parameters.Add("@flag", request.flag);
            parameters.Add("@STATUS", request.STATUS);

            var result = await Connection.QueryAsync<dynamic>(
                "ODM_LV_Get_Rate_Paramters",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<dynamic> GetRateForAllocation(ODM_LV_SelectRateRequest request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@tender_cate_id", request.tender_cate_id);
            parameters.Add("@work_type_cd", request.work_type_cd);
            parameters.Add("@work_cd", request.work_cd);
            parameters.Add("@rate_duration_id", request.rate_duration_id);

            var result = await Connection.QueryAsync<dynamic>(
                "ODM_LV_SelectRate_For_Allocation",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        public async Task<IEnumerable<dynamic>> GetNotesheetODM(string finYear, string jobNo)
        {
            return await Connection.QueryAsync(
                "RPT_Notesheet_ODM_LV",
                new
                {
                    fin_year = finYear,
                    job_no = jobNo
                },
                commandType: CommandType.StoredProcedure
            );
        }
        public async Task<IEnumerable<dynamic>> GetNotesheetTaxCalc(string jobNo, string finYear)
        {
            return await Connection.QueryAsync(
                "RPT_ODM_LV_Notesheet_TaxCalc",
                new
                {
                    job_no = jobNo,
                    fin_year = finYear
                },
                commandType: CommandType.StoredProcedure
            );
        }
        public async Task<IEnumerable<dynamic>> GetROData(string finYear, string jobNo, string vendorId, string woNo)
        {
            return await Connection.QueryAsync(
                "RPT_ODM_LV_RO_new",
                new
                {
                    fin_year = finYear,
                    job_no = jobNo,
                    Vendor_id = vendorId,
                    wo_no = woNo
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<dynamic>> GetPendingROList()
        {
          

            var result = await Connection.QueryAsync(
                "ODM_LV_GetPendingROList",
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public async Task<IEnumerable<dynamic>> GetJobAllocationNoteSheetPrint(
    string financial_year,
    string job_no,
    string? avak_ref_id,
    bool audit_all)
        {
            

            var parameters = new DynamicParameters();
            parameters.Add("@financial_year", financial_year);
            parameters.Add("@job_no", job_no);
            parameters.Add("@avak_ref_id", avak_ref_id);
            parameters.Add("@audit_all", audit_all);

            var result = await Connection.QueryAsync<dynamic>(
                "ODM_LV_JobAllocation_Notesheet_Print",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }
    }


}
