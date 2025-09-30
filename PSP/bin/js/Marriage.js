
function AddNewMarriage() {
    // Format dates properly
    function formatDate(dateStr) {
        if (!dateStr) return null;
        var date = new Date(dateStr);
        if (isNaN(date)) return null;
        return date.toISOString(); // output: "2025-09-13T00:00:00.000Z"
    }

    var churchName = $('#ddChurchName').val()

    var formData = {
        ChurchName: churchName,
        RegistrationNo: $('#txtMarriageNumber').val(),
        PlaceOfMarriage: $('#txtPlaceMarriage').val(),
        DateOfMarriage: formatDate($('#txtDOM').val()),
        MinisterOfMarriage: $('#txtMinisterMarriage').val(),
        ChurchOfMarriage: $('#txtChurchMarriage').val(),
        IsReligionConversion: $('#txtConversion').prop('checked') ? 'Yes' : 'No',
        BridegroomBaptismParish: $('#txtBridegroomBaptismParish').val(),
        BrideBaptismParish: $('#txtBrideBaptismParish').val(),
        BridegroomParish: $('#txtBridegroomParish').val(),
        BrideParish: $('#txtBrideParish').val(),
        BrideName: $('#txtBrideName').val(),
        BridegroomName: $('#txtBridegroomName').val(),
        BridegroomSurname: $('#txtBridegroomSurname').val(),
        BrideSurname: $('#txtBrideSurname').val(),
        BridegroomDOB: formatDate($('#txtBridegroomDOB').val()),
        BrideDOB: formatDate($('#txtBrideDOB').val()),
        BridegroomAge: $('#txtBridegroomAge').val(),
        BrideAge: $('#txtBrideAge').val(),
        BridegroomPOB: $('#txtBridegroomPOB').val(),
        BridePOB: $('#txtBridePOB').val(),
        BridegroomStatus: $('#txtBridegroomStatus').val(),
        BrideStatus: $('#txtBrideStatus').val(),
        BridegroomDofBaptism: formatDate($('#txtBridegroomDofBaptism').val()),
        BrideDofBaptism: formatDate($('#txtBrideDofBaptism').val()),
        BridegroomCofBaptism: $('#txtBridegroomCofBaptism').val(),
        BrideCofBaptism: $('#txtBrideCofBaptism').val(),
        BridegroomPofConfirmation: $('#txtBridegroomPofConfirmation').val(),
        BridePofConfirmation: $('#txtBridePofConfirmation').val(),
        BridegroomDofConfirmation: formatDate($('#txtBridegroomDofConfirmation').val()),
        BrideCofConfirmation: formatDate($('#txtBrideCofConfirmation').val()),
        BridegroomOccupation: $('#txtBridegroomOccupation').val(),
        BrideOccupation: $('#txtBrideOccupation').val(),
        BridegroomReAddress: $('#txtBridegroomReAddress').val(),
        BrideReAddress: $('#txtBrideReAddress').val(),
        BridegroomCountry: $('#txtBridegroomCountry').val(),
        BrideCountry: $('#txtBrideCountry').val(),
        BridegroomFName: $('#txtBridegroomFName').val(),
        BrideFName: $('#txtBrideFName').val(),
        BridegroomMName: $('#txtBridegroomMName').val(),
        BrideMName: $('#txtBrideMName').val(),
        BridegroomWName: $('#txtBridegroomWName').val(),
        BrideWName: $('#txtBrideWName').val(),
        BridegroomDomicile: $('#txtBridegroomDomicile').val(),
        BrideDomicile: $('#txtBrideDomicile').val(),
        BannLicence: $('#txtBannLicence').val(),
        Impediments: $('#txtImpediments').val(),
        Notes: $('#txtNotes').val(),
        // MarriageReport: getMarriageReport()
    };

    console.log(formData);

    $.ajax({
        type: 'POST',
        url: 'SaveNewMarriageOn',
        data: JSON.stringify(formData),
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            alert('Data submitted successfully!');
            location.reload();
        },
        error: function (xhr, status, error) {
            alert('An error occurred: ' + error);
        }
    });
}

function OnAddNewMarriageCommunion() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var RegisterNo = $("#txtRegNo").val();
    var Marriageheldattheparishof = $("#txtMarriageParish").val();
    var BridegroomFamilyNumber = $("#familyNumberBridegroom").val();
    var BrideFamilyNumber = $("#familyNumberBride").val();
    
    if ($("#txtDOM").val() != "") {
        var date = new Date($("#txtDOM").val());
        // Format date as "YYYY-MM-DD"
        Dateofmarriage = date.toISOString().split('T')[0]; // "2023-03-07"
    }
    else {
        Dateofmarriage = ""; // Or handle as needed
    }
    var year = new Date(Dateofmarriage).getFullYear();
    var marriageNumber = `MR${year}${RegisterNo}`;
    var RegisterNo = marriageNumber;

    var Placeofmarriage = $("#txtPOM").val();
    var BridegroomName = $("#txtBGN").val();
    var Surname = $("#txtBGSurName").val();
    var BrideName = $("#txtBN").val();
    var BSurname = $("#txtBSurName").val();
    var BridegroomFatherSurName = $("#txtBDFSN").val();
    var BridegroomFatherName = $("#txtBDFN").val();
    var BridegroomMotherSurName = $("#txtBGMSN").val();
    var BridegroomMotherName = $("#txtBGMN").val();
    var BrideFatherSurName = $("#txtBFSN").val();
    var BrideFatherName = $("#txtBFN").val();
    var BrideMotherSurName = $("#txtBMSN").val();
    var BrideMotherName = $("#txtBMN").val();
    var BridegroomDOBAge = $("#txtBGA").val();
    var BridegDOBAge = $("#txtBA").val();
    var BridegroomReligion = $("#txtBGR").val();
    var BrideReligion = $("#txtBR").val();
    var BridegroomNationality = $("#txtBGNationality").val();
    var BrideNationality = $("#txtBNationality").val();
    var BridegroomDomicile = $("#txtBGDo").val();
    var BrideDomicile = $("#txtBDo").val();
    var BridegroomOccupation = $("#txtBGO").val();
    var BrideOccupation = $("#txtBO").val();
    var WitnessName1 = $("#txtWitnessname1").val();
    var WitnessSurName1 = $("#txtWitnesssr1").val();
    var WitnessDomicile1 = $("#txtWitnessDo1").val();
    var WitnessName2 = $("#txtWitnessname2").val();
    var WitnessSurName2 = $("#txtWitnesssr2").val();
    var WitnessDomicile2 = $("#txtWitnessDo2").val();
    var Minister = $("#txtMinister").val();
    var Remarks = $("#txtRemarks").val();

    
    var holyCommunionmViewModelObj = {
        BridegroomFamilyNumber: BridegroomFamilyNumber,
        BrideFamilyNumber: BrideFamilyNumber,
        ChruchName: ChruchName,
        Marriageheldattheparishof, Marriageheldattheparishof,
        RegisterNo, RegisterNo,
        Dateofmarriage, Dateofmarriage,
        Placeofmarriage, Placeofmarriage,
        BridegroomName, BridegroomName,
        Surname, Surname,
        BrideName, BrideName,
        BSurname, BSurname,
        BridegroomFatherSurName, BridegroomFatherSurName,
        BridegroomFatherName, BridegroomFatherName,
        BridegroomMotherSurName, BridegroomMotherSurName,
        BridegroomMotherName, BridegroomMotherName,
        BrideFatherSurName, BrideFatherSurName,
        BrideFatherName, BrideFatherName,
        BrideMotherSurName, BrideMotherSurName,
        BrideMotherName, BrideMotherName,
        BridegroomDOBAge, BridegroomDOBAge,
        BridegDOBAge, BridegDOBAge,
        BridegroomReligion, BridegroomReligion,
        BrideReligion, BrideReligion,
        BridegroomNationality, BridegroomNationality,
        BrideNationality, BrideNationality,
        BridegroomDomicile, BridegroomDomicile,
        BrideDomicile, BrideDomicile,
        BridegroomOccupation, BridegroomOccupation,
        BrideOccupation, BrideOccupation,
        WitnessName1, WitnessName1,
        WitnessSurName1, WitnessSurName1,
        WitnessDomicile1, WitnessDomicile1,
        WitnessName2, WitnessName2,
        WitnessSurName2, WitnessSurName2,
        WitnessDomicile2, WitnessDomicile2,
        Minister, Minister,
        Remarks, Remarks
        
    };



    $.ajax({
        type: 'POST',
        url: '../PSPMarriage/SaveNewMarriage',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{holyCommunionmViewModel:" + JSON.stringify(holyCommunionmViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddMarriage";
            // Now append your query string variables to baseUrl
            // Ex : baseUrl=baseUrl+"?searchString=testing"; 
            window.location.href = baseUrl;
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

//$(function () {
//    $(".datepicker").datepicker();
//    //$('#tblStudent').DataTable();
//   // $('#example').DataTable();
//});

function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

function OnSearchByBrideGroomName()
{
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtBGName").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetMarriageDetailsByBridGroomName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
            cache: false,
            success: function (result) {
                
                $("#tbtbody").empty();
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {
                    
                   
                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                       "<td><a href='javascript:;' onclick='OnFullViewMarriageItem(this)'>" + result.message[i].BridegroomName + "</a></td>" +
                                      "<td>" + result.message[i].BrideName + "</td>" +
                                      "<td>" + result.message[i].Dateofmarriage + "</td>" +
                                      "<td>" + result.message[i].Placeofmarriage + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertMarriageItem(this)'>View Certificate</a></td>" +
                                     "<td><a href='javascript:;' onclick='OnEditMarriageItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
                                      "</tr>";
                            tbodyHTML = tbodyHTML + tblHTML;
                            index++;
                                 
                        }
                     
                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                    }                              

            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
    else
    {
        alert("Please select atleast one Collage Name");
    }

}

function OnSearchByBrideName() {
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtBName").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetMarriageDetailsByBridName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
            cache: false,
            success: function (result) {

                $("#tbtbody").empty();
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                       "<td><a href='javascript:;' onclick='OnFullViewMarriageItem(this)'>" + result.message[i].BridegroomName + "</a></td>" +
                                      "<td>" + result.message[i].BrideName + "</td>" +
                                      "<td>" + result.message[i].Dateofmarriage + "</td>" +
                                      "<td>" + result.message[i].Placeofmarriage + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertMarriageItem(this)'>View Certificate</a></td>" +
                                        "<td><a href='javascript:;' onclick='OnEditMarriageItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
                                      "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                }



            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
    else {
        alert("Please select atleast one Collage Name");
    }

}

function OnEditMarriageItem(ctr) {
    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $('#ddChurchName').val();
    window.location.href = "EditMarriage?RegistrationNo=" + encodeURIComponent(regBaptismNo) + "&ChurchName=" + encodeURIComponent(churchName);
}


function OnCertMarriageItem(ctr) {
    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $('#ddChurchName').val();
    window.location.href = "ViewCertificates?RegistrationNo=" + encodeURIComponent(regBaptismNo) + "&ChurchName=" + encodeURIComponent(churchName);

}
function OnPreCertMarriageItem(ctr) {
    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $('#ddChurchName').val();

    window.location.href = "ViewPreCertificates?RegistrationNo=" + encodeURIComponent(regBaptismNo) + "&ChurchName=" + encodeURIComponent(churchName);

}
function decodeSymbols(input) {
    return decodeURIComponent(input);
}

function PayCertificateBill(Registerno,Id) {
    var Registernos = decodeSymbols(Registerno)
    $("#FamilyId").val(Id);
    
    $('#StringIdForOtherTypeBil').val(Registernos);
    var churchName = $("#ddChurchName").val();
    $('#ChurchName').val(churchName);
    //window.location.href = "ViewCertificates?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;

}
function OnFullViewMarriageItem(ctr) {
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewMarriage?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}



