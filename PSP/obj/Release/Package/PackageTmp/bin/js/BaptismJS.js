function AddNewBaptism() {
    var BaptismData = {
        chruchName: $("#ddChruchName").val(),
        RegBaptismNo: $("#txtRegBaptismNo").val(),
        PlaceofBaptism: $("#txtPlaceBaptism").val(),
        DateofBaptism: $("#txtDateBaptism").val(),
        BaptismCountry: $("#txtBaptismCountry").val(),
        Minister: $("#txtMinister").val(),
        FirstName: $("#txtFName").val(),
        LastName: $("#txtLName").val(),
        DOB: $("#txtdob").val(),
        Age: $("#txtAge").val(),
        PlaceOfBirth: $("#txtPlaceOfBirth").val(),

        Gender: $('input[name="gender"]:checked').map(function () {
            return $(this).val();
        }).get().join(', '),

        FatherName: $("#txtFatherName").val(),
        MotherName: $("#txtMotherName").val(),
        FReligion: $("#txtReligionF").val(),
        MReligion: $("#txtReligionM").val(),
        FDomicile: $("#txtDomicileF").val(),
        MDomicile: $("#txtDomicileM").val(),
        FOccupation: $("#txtOccupationF").val(),
        MOccupation: $("#txtOccupationM").val(),
        GodParent1: $("#txtGodParent1").val(),
        GodParent2: $("#txtGodParent2").val(),
        GodParentplace1: $("#txtGodParentplace1").val(),
        GodParentplace2: $("#txtGodParentplace2").val(),
        Notes: $("#txtNotes").val(),

        ConfirmationDate: $("#txtconfirmationDate").val(),
        ConfirmationRegister: $("#txtconfirmationRegister").val(),
        ConfirmationPlace: $("#txtconfirmationPlace").val(),

        FhcDate: $("#txtfhcDate").val(),
        FhcRegister: $("#txtfhcRegister").val(),
        FhcPlace: $("#txtfhcPlace").val(),

        MarriageDate: $("#txtmarriageDatet").val(),
        MarriedInParish: $("#married-in-parish").is(":checked"),
        MarriedRegister: $("#married-in-parish").is(":checked") ? $("#married-register").val() : '',
        MarriagePlace: $("#txtmarriagePlace").val(),
        Spouse: $("#txtspouse").val(),

        DeathDate: $("#txtdeathDate").val(),
        DeathRegister: $("#txtdeathRegister").val(),
        DeathPlace: $("#txtdeathPlace").val(),

        SocialOccupation: $("#txtSocialOccupation").val(),
        Community: $("#txtCommunity").val(),
        Remark1: $("#txtRemark1").val(),
        Remark2: $("#txtRemark2").val()
    };


    console.log(BaptismData);

    $.ajax({
        url: 'SaveBaptism',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(BaptismData),
        success: function (response) {
            alert(response.message);
            location.reload();
        },
        error: function (xhr, status, error) {
            console.error('Error sending data:', error);
        }
    });
}



//function OnAddNewBaptism() {
//    debugger;
//    function formatDate(date) {
//        if (date instanceof Date && !isNaN(date)) {
//            var day = ("0" + date.getDate()).slice(-2);
//            var month = ("0" + (date.getMonth() + 1)).slice(-2);
//            var year = date.getFullYear();
//            return year + "-" + month + "-" + day;
//        }
//        return "";
//    }

//    var DOBaptism = $("#txtDOBaptism").val();
//    var formattedDOBaptism = DOBaptism ? formatDate(new Date(DOBaptism)) : "";

//    var DOB = $("#txtDOB").val();
//    var formattedDOB = DOB ? formatDate(new Date(DOB)) : "";

//    var MOD = $("#txtMOD").val();
//    var formattedMOD = MOD ? formatDate(new Date(MOD)) : "";

//    var FamilyNumber = $("#familyNumber").val();
//    var ChruchName = $("#ddChruchName").val();
//    var No = $("#txtNo").val();
//    //var DOBaptism = "";
//    //if ($("#txtDOBaptism").val() != "") {
//    //    DOBaptism = new Date($("#txtDOBaptism").val());
//    //}
//    //else {
//    //    DOBaptism = "";
//    //}

//    var year = new Date(DOBaptism).getFullYear();
//    var BaptismNumber = `BC${year}${No}`;
//    var No = BaptismNumber;
//    //var DOB = "";
//    //if ($("#txtDOB").val() != "") {
//    //    DOB = new Date($("#txtDOB").val());
//    //}
//    //else {
//    //    DOB = "";
//    //}
//    var Age = $("#txtAge").val();
//    var PlaceOfBirth = $("#txtPlaceOfBirth").val();
//    var Name = $("#txtName").val();
//    var MotherTongue = $("#txtSurname").val();
//    var Sex = $("#txtSex").val();
//    var FatherName = $("#txtFatherName").val();
//    var Sakrament = $("#txtFatherSurName").val();
//    var MotherName = $("#txtMotherName").val();
//    var MotherSurName = $("#txtMotherSurName").val();
//    var Nationality = $("#txtNationality").val();
//    var Domicile = $("#txtDomicile").val();
//    var Occupation = $("#txtOccupation").val();
//    var GodFather = $("#txtGodFather").val();
//    var GodMother = $("#txtGodMother").val();
//    var PlaceofBaptism = $("#txtPlaceofBaptism").val();
//    var Minister = $("#txtMinister").val();
//    var Remark = $("#txtRemark").val();
//    var BaptimalName = $("#txtBaptim").val();
//    var GodMotherParish = $("#txtGMP").val();
//    var GodFatherParish = $("#txtGFP").val();
//    var NameOfParishPrisest = $("#txtNameOfPrisest").val();
//    var SignOfPrisest = $("#txtSignOfPrisest").val();

//    var ZoneName = $("#txtZoneName").val();
//    var ZoneCode = $("#txtZoneCode").val();
//    var ZonePatron = $("#txtZonePatron").val();
//    var Remark2 = $("#txtRemark1").val();

//    //var MOD = "";

//    //if ($("#txtMOD").val() != "") {
//    //    MOD = new Date($("#txtMOD").val());
//    //}
//    //else {
//    //    MOD = "";
//    //}

//    var PlaceMarriage = $("#txtPlaceMarriage").val();
    

//    var baptismViewModelObj = {
//        MOD: formattedMOD,
//        PlaceMarriage: PlaceMarriage,
//        FamilyNumber: FamilyNumber,
//        ChruchName: ChruchName,
//        No: No,
//        DOBaptism: formattedDOBaptism,
//        DOB: formattedDOB,
//        Age: Age,
//        PlaceOfBirth: PlaceOfBirth,
//        Name: Name,
//        MotherTongue: MotherTongue,
//        Sex: Sex,
//        FatherName: FatherName,
//        Sakrament: Sakrament,
//        MotherName: MotherName,
//        MotherSurName: MotherSurName,
//        Nationality: Nationality,
//        Domicile: Domicile,
//        Occupation: Occupation,
//        GodFather: GodFather,
//        GodMother: GodMother,
//        PlaceofBaptism: PlaceofBaptism,
//        Minister: Minister,
//        Remark: Remark,
//        BaptimalName: BaptimalName,
//        GodMotherParish: GodMotherParish,
//        GodFatherParish: GodFatherParish,
//        NameOfParishPrisest: NameOfParishPrisest,
//        SignOfPrisest: SignOfPrisest,
//        ZoneName: ZoneName,
//        ZoneCode: ZoneCode,
//        ZonePatron: ZonePatron,
//        Remark2: Remark2
//    };
//    console.log(baptismViewModelObj);
//    $.ajax({
//        type: 'POST',
//        url: 'SaveNewBaptism',
//        dataType: 'json',
//        contentType: 'application/json; charset=utf-8',
//        data: JSON.stringify(baptismViewModelObj),
//        success: function (result) {
//            console.log("Success:", result);
//            alert(result.message);
//        },
//        error: function (xhr, ajaxOptions, thrownError) {
//            console.error("AJAX Error:", thrownError);
//            alert("An error occurred: " + thrownError);
//        }
//    });


//}


function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

function OnSearchChurchByNo()
{
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtNo").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetChruchDetailsByNo',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, No: No }),
            cache: false,
            success: function (result) {
                
                $("#tbtbody").empty();
                var index = 0;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {
                    
                   
                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td>" + result.message[i].Name + "</td>" +
                                      "<td>" + result.message[i].DateOfBirth + "</td>" +
                                      "<td>" + result.message[i].DateOfBaptism + "</td>" +
                                      "<td>" + result.message[i].Sex + "</td>" +
                                      "<td><a href='view_baptism_certificate.html'>View Certificate</a></td>"+
                                      "<td><a href='javascript:;' onclick='OnEditBaptismItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
                                      "</tr>";
                            tbodyHTML = tbodyHTML + tblHTML;
                            index++;
                                 
                        }
                     
                    $("#tbtbody").html(tbodyHTML);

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

//function OnSearchChurchByName()
//{
//    var chruchName = $("#ddChruchName").val();
//    var Name = $("#txtName").val();
//    if (chruchName != "") {
//        $.ajax({
//            type: 'POST',
//            url: 'GetChruchDetailsByName',
//            dataType: 'json',
//            cache: false,
//            contentType: 'application/json; charset=utf­8',
//            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
//            cache: false,
//            success: function (result) {

//                $("#tbtbody").empty();
//                var index = 1;
//                var tbodyHTML = "";
//                if (result != null && result.message != null && result.message.length > 0) {


//                    for (i = 0; i < result.message.length; ++i) {
//                        var tblHTML = "<tr>" +
//                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
//                                      "<td>" + index + "</td>" +
//                                      "<td><a href='javascript:;' onclick='OnFamilyBaptismItem(this)'>" + result.message[i].Name + "</a></td>" +
//                                      "<td>" + result.message[i].DateOfBirth + "</td>" +
//                                      "<td>" + result.message[i].DateOfBaptism + "</td>" +
//                                      "<td>" + result.message[i].Sex + "</td>" +
//                                      "<td><a href='javascript:;' onclick='OnCertBaptismItem(this)'>View Certificate</a></td>" +
//                                      "<td><a href='javascript:;' onclick='OnEditBaptismItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
//                                      "</tr>";
//                        tbodyHTML = tbodyHTML + tblHTML;
//                        index++;

//                    }

//                    $("#tbtbody").html(tbodyHTML);

//                    GetTablePagging();
//                }



//            },
//            error: function (xhr, ajaxOptions, thrownError) {
//                // debugger;
//                alert(thrownError);
//            }
//        });
//    }
//    else {
//        alert("Please select atleast one Collage Name");
//    }
//}

//function OnEditBaptismItem(ctr)
//{
//    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
//    window.location.href = "EditBaptism?Id=" + NestId + "&C=" + $("#ddChruchName").val();
//}

function OnEditBaptismItem(ctr) {
    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $("#ddChruchName").val();
    window.location.href = "EditBaptism?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;
}

function OnCertBaptismItem(ctr) {

    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $("#ddChruchName").val();
    window.location.href = "ViewCertificates?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;
     
}
function OnPreCertBaptismItem(ctr) {

    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $("#ddChruchName").val();
    window.location.href = "ViewPreCertificates?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;

}


function decodeSymbols(input) {
    return decodeURIComponent(input);
}

function PayCertificateBill(regBaptismNo) {
    var Id = decodeSymbols(regBaptismNo)
    $('#StringIdForOtherTypeBil').val(Id);
    var churchName = $("#ddChruchName").val();
    $('#ChurchName').val(churchName);
    //window.location.href = "ViewCertificates?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;

}

function OnFamilyBaptismItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewBaptism?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}

function OnDeleteBaptismItem(id) {
    debugger;
    var chruchName = $("#ddChruchName").val();
    var RegBaptismNo = id;


    if (confirm("Are you sure you want to delete this?")) {
       
            $.ajax({
                type: 'POST',
                url: 'DeleteBaptismDetails',
                dataType: 'json',
                cache: false,
                contentType: 'application/json; charset=utf­8',
                data: JSON.stringify({ chruchName: chruchName, RegBaptismNo: RegBaptismNo }),
                cache: false,
                success: function (result) {
                    console.log(result);
                    location.reload();
                   
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    // debugger;
                    alert(thrownError);
                }
            });
     
    }
    else {
        return false;
    }    
}