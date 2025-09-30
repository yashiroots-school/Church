
//document.getElementById('btnSubmit').addEventListener('click', function () {
//    var isValid = true;
//    var requiredFields = document.querySelectorAll('.form-control[required]');

//    requiredFields.forEach(function (field) {
//        if (field.value.trim() === '') {
//            isValid = false;
//            field.classList.add('is-invalid');
//        } else {
//            field.classList.remove('is-invalid');
//        }
//    });

//    if (isValid) {
//        OnAddNewBurial();
//    } else {
//        alert('Please fill out all required fields.');
//    }
//});
$(function () {
    $(".datepicker").datepicker(
        {
            dateFormat: 'dd/mm/yy'
        }
    );
});
function PayCertificateBill(Registerno, Id) {
    debugger
    var Registernos = (Registerno)
    $("#FamilyId").val(Id);

    $('#StringIdForOtherTypeBil').val(Registernos);
    var churchName = $("#ddChruchName").val();
    $('#ChurchName1').val(churchName);
    //window.location.href = "ViewCertificates?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;

}
function OnAddNewBurial() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var No = $("#txtNo").val();

    var DOB = $("#txtDOB").val() ? new Date($("#txtDOB").val()).toISOString().slice(0, 10) : "";
    var DateOfDeath = $("#txtDODeath").val() ? new Date($("#txtDODeath").val()).toISOString().slice(0, 10) : "";
    var DateOfBurial = $("#txtDOBurial").val() ? new Date($("#txtDOBurial").val()).toISOString().slice(0, 10) : "";
    //var DateOfDeath = "";
    //if ($("#txtDODeath").val() != "") {
    //    DateOfDeath = new Date($("#txtDODeath").val());
    //}
    //else {
    //    DateOfDeath = "";
    //}

    var year = new Date(DateOfDeath).getFullYear();
    var DeathNumber = `EF${year}${No}`;
    var No = DeathNumber;

    //var DOB = "";
    //if ($("#txtDOB").val() != "") {
    //    DOB = new Date($("#txtDOB").val());
    //}
    //else {
    //    DOB = "";
    //}


    //var DateOfBurial = "";
    //if ($("#txtDOBurial").val() != "") {
    //    DateOfBurial = new Date($("#txtDOBurial").val());
    //}
    //else {
    //    DateOfBurial = "";
    //}
    var Age = $("#txtAge").val();
    var Name = $("#txtName").val(); 
    var Sex = $("#txtSex").val();
    var FatherName = $("#txtFatherName").val();
    var MotherName = $("#txtMotherName").val();
    var PartnerName = $("#txtPartnerName").val();
    var Residence = $("#txtResidence").val();
    var Community = $("#txtCommunity").val();
    var Cemetery = $("#txtCemetery").val();
    var Minister = $("#txtMinister").val();
    var Remarks = $("#txtRemarks").val();
    var ParishPrist = $("#txtparishPrist").val();
    var PlaceOfBirth = $("#txtPOD").val();
    var PlaceOfBurial = $("#txtPOB").val();
    var Profession = $("#txtProfession").val();
    var FamilyNoInParishReg = $("#txtfamilyReg").val();
    var ParishDioOfOrigin = $("#txtParishOrigin").val();
    var Confession = $("#txtConfession").val();
    var HolyCommunion = $("#txtHolycom").val();
    var AnointingOfSick = $("#txtSick").val();
    var CauseOfDeath = $("#txtDeath").val();
    var PlaceBurial = $("#txtPlaceBurial").val();
    var MotherTongue = $("#txtMotherTongue").val();
         

    var baptismViewModelObj = {
        ChruchName: ChruchName,
        PlaceBurial: PlaceBurial,
        MotherTongue: MotherTongue,
        DOB: DOB,
        Name: Name,
        Sex: Sex,
        Age: Age,
        FatherName: FatherName,
        MotherName: MotherName,
        PartnerName: PartnerName,
        Residence: Residence,
        Community: Community,
        DateOfDeath: DateOfDeath,
        DateOfBurial: DateOfBurial,
        Cemetery: Cemetery,
        Minister: Minister,
        Remarks: Remarks,
        ParishPrist:ParishPrist,
        PlaceOfBirth: PlaceOfBirth,
        PlaceOfBurial: PlaceOfBurial,
        No: No,
        Profession: Profession,
        FamilyNoInParishReg: FamilyNoInParishReg,
        ParishDioOfOrigin: ParishDioOfOrigin,
        Confession: Confession,
        HolyCommunion: HolyCommunion,
        AnointingOfSick: AnointingOfSick,
        CauseOfDeath: CauseOfDeath
    };

    $.ajax({
        type: 'POST',
        url: 'SaveNewBurial',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{burialViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "ViewDetails";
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
//    //$('#example').DataTable();
//    //var d = getParameterByName("Id");
//    //if(d != null)
//    //{
//    //    alert(d);
//    //}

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

function OnSearchChurchByNo() {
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
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                       "<td><a href='javascript:;' onclick='OnFullViewBurialItem(this)'>" + result.message[i].Name + "</a></td>" +
                                       "<td>" + result.message[i].PlaceOfBirth + "</td>" +
                                      "<td>" + result.message[i].DateOfDeath + "</td>" +
                                      "<td>" + result.message[i].PlaceOfBurial + "</td>" +
                                      "<td>" + result.message[i].DateOfBurial + "</td>" +
                                      "<td>" + result.message[i].Sex + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertBurialItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBurialItem(this)'><i class='fa fa-edit'> </i></a>/ <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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

function OnSearchChurchByName() {
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    if (chruchName != "") {
        $.ajax({
            type: 'POST',
            url: 'GetChruchDetailsByName',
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
                                      "<td><a href='javascript:;' onclick='OnFullViewBurialItem(this)'>" + result.message[i].Name + "</a></td>" +
                                        "<td>" + result.message[i].PlaceOfBirth + "</td>" +
                                      "<td>" + result.message[i].DateOfDeath + "</td>" +
                                      "<td>" + result.message[i].PlaceOfBurial + "</td>" +
                                      "<td>" + result.message[i].DateOfBurial + "</td>" +
                                      "<td>" + result.message[i].Sex + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertBurialItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBurialItem(this)'><i class='fa fa-edit'> </i></a>/ <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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

function OnEditBurialItem(ctr)
{
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditBurial?Id=" + NestId + "&C=" + $("#ddChruchName").val();    

}

function OnCertBurialItem(ctr) {
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "ViewCertificates?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}
function OnPreCertBurialItem(ctr) {
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "ViewPreCertificates?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}

function OnFullViewBurialItem(ctr) {
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewBurial?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}

function OnDeleteChurchById(id) {
    debugger;
    var chruchName = $("#ddChruchName").val();
    var Id = id;

    if (confirm("Are you sure you want to delete this?")) {

        $.ajax({
            type: 'POST',
            url: 'DeleteBurialDetailsById',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, id: Id }),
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
                                      "<td><a href='javascript:;' onclick='OnFullViewBurialItem(this)'>" + result.message[i].Name + "</a></td>" +
                                        "<td>" + result.message[i].PlaceOfBirth + "</td>" +
                                      "<td>" + result.message[i].DateOfDeath + "</td>" +
                                      "<td>" + result.message[i].PlaceOfBurial + "</td>" +
                                      "<td>" + result.message[i].DateOfBurial + "</td>" +
                                      "<td>" + result.message[i].Sex + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertBurialItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBurialItem(this)'><i class='fa fa-edit'> </i></a>/ <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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
        return false;
    }
}

