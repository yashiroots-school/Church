function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}
$(function () {
    var RegistrationNo = getParameterByName("RegistrationNo");
    var ChurchName = getParameterByName("ChurchName");
    if (RegistrationNo && ChurchName) {
        GetMarriageDetailsData(RegistrationNo, ChurchName);
    }
});

function GetMarriageDetailsData(RegistrationNo, ChurchName)
{
    $.ajax({
        type: 'POST',
        url: 'GetPremarriageCertificateDetails',
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ RegistrationNo: RegistrationNo, ChurchName: ChurchName }), 
        success: function (result) {
            console.log(result);

            if (result != null && result.message != null) {
            
                var data = result.message;

                $("#txtMarriageParish").html(data.PlaceOfMarriage);
                $("#txtRegNo").html(data.RegistrationNo);
                $("#txtDOM").html(formatDate(data.DateOfMarriage)); // Ensure formatDate can handle this format
                $("#txtPOM").html(data.PlaceOfMarriage);

                // Correcting the attributes
                $("#txtBridegroomDofBaptism").html(formatDate(data.BridegroomDofBaptism)); 
                $("#txtBridegroomDof").html(formatDate(data.BrideDofBaptism)); 

                $("#txtBridegroomFName").html(data.BridegroomFName);
                $("#txtBridegroomMName").html(data.BridegroomMName);

                $("#txtBGN").html(data.BridegroomName);
                $("#txtBGSurName").html(data.BridegroomSurname);

                $("#txtBN").html(data.BrideName);
                $("#txtBSurName").html(data.BrideSurname);

                $("#txtBDFSN").html(data.BrideFName);
                $("#txtBDFN").html(data.BridegroomFName);

                $("#txtBGMSN").html(data.BridegroomMName);
                $("#txtBGMN").html(data.BridegroomMName);

                

                $("#txtBMSN").html(data.BrideFName);
                $("#txtBMN").html(data.BrideMName);



                $("#txtBGA").html(formatDate(data.BridegroomDOB));
                $("#txtBA").html(formatDate(data.BrideDOB));

                $("#txtBGR").html(data.BridegroomStatus);
                $("#txtBR").html(data.BrideStatus);

                $("#txtBGNationality").html(data.BridegroomCountry);
                $("#txtBNationality").html(data.BrideCountry);
                $("#txtBGDo").html(data.BridegroomDomicile);
                $("#txtBDo").html(data.BrideDomicile);
                $("#txtBGO").html(data.BridegroomOccupation);
                $("#txtBO").html(data.BrideOccupation);
                $("#txtWitnessname1").html(data.BridegroomWName || ''); // Handle potential null values
                $("#txtWitnessname2").html(data.BrideWName || '');
                $("#txtWitnesssr1").html(data.WitnessSurName1 || '');
                $("#txtWitnessDo1").html(data.WitnessDomicile1 || '');
                //$("#txtWitnessname2").html(data.WitnessName2 || '');
                $("#txtWitnesssr2").html(data.WitnessSurName2 || '');
                $("#txtWitnessDo2").html(data.WitnessDomicile2 || '');
                $("#txtMinister").html(data.MinisterOfMarriage);
                $("#txtRemarks").html(data.Notes || ''); // Handle potential null values
                $("#licence").html(data.BannLicenceName || '');
                $("#bridegrromAddress").html(data.BridegroomReAddress||'');
                $("#brideAddress").html(data.BrideReAddress || '');
                $("#bridegroomProfession").html(data.BridegroomOccupation || '');
                $("#brideprofession").html(data.BrideOccupation || '');

                // Update for MarriageReport if applicable
                if (data.MarriageReport && data.MarriageReport.length > 0) {
                    var report = data.MarriageReport[0];
                    $("#txtReportIssueDate").html(formatDate(report.IssueDate)); // Ensure formatDate can handle this format
                    $("#txtReportRemark").html(report.Remark || '');
                }
            }
        },


        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function formatDate(jsonDate) {
    if (!jsonDate) return '';
    var timestamp = jsonDate.replace(/\/Date\((-?\d+)\)\//, '$1');
    var date = new Date(parseInt(timestamp));
    return ("0" + date.getDate()).slice(-2) + "/" +
        ("0" + (date.getMonth() + 1)).slice(-2) + "/" +
        date.getFullYear();
}
//function formatDate(dateString) {
//    if (!dateString) return '';
//    var dt = new Date(parseInt(dateString.replace(/\/Date\((\d+)\)\/$/, '$1')));
//    return dt.toISOString().split('T')[0]; // Format as yyyy-mm-dd
//}