

function OnAddNewConfirmation() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    var DateofBaptism = "";
    if ($("#txtDOB").val() != "") {
        DateofBaptism = new Date($("#txtDOB").val());
    }
    else {
        DateofBaptism = "";
    }

    var DateofConfirmation = "";
    if ($("#txtDOC").val() != "") {
        DateofConfirmation = new Date($("#txtDOC").val());
    }
    else {
        DateofConfirmation = "";
    }
    var Surname = $("#txtSurName").val();
    var gender = $("#txtSex").val();
    var FatherName = $("#txtFName").val();
    var MotherName = $("#txtMName").val();
    var PlaceofBaptism = $("#txtPOB").val();
    var Residence = $("#txtResidence").val();
    var GodFather = $("#txtGodFather").val();
    var GodMother = $("#txtGODMother").val();
    var PlaceofConfirmation = $("#txtPOC").val();
    var MinisterofConfirmation = $("#txtMOC").val();
    var No = $("#txtNo").val();

    var holyCommunionmViewModelObj = {
        ChruchName: ChruchName,
        Name: Name,
        Surname: Surname,
        gender : gender,
        FatherName: FatherName,
        MotherName: MotherName,
        DateofBaptism: DateofBaptism,
        PlaceofBaptism: PlaceofBaptism,
        Residence: Residence,
        GodFather: GodFather,
        GodMother: GodMother,
        DateofConfirmation: DateofConfirmation,
        PlaceofConfirmation: PlaceofConfirmation,
        MinisterofConfirmation: MinisterofConfirmation,
        No:No
    };



    $.ajax({
        type: 'POST',
        url: 'SaveNewConfirmation',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{holyCommunionmViewModel:" + JSON.stringify(holyCommunionmViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddConfirmation";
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


$(function () {
    $(".datepicker").datepicker(
        {
            dateFormat: 'dd/mm/yy'
        }
    );
    //$('#tblStudent').DataTable();
  //  $('#example').DataTable();
});

function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

function OnSearchConfirmationByName()
{
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetConfirmationModuleByName',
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
                                      "<td><a href='javascript:;' onclick='OnFullViewItem(this)'>" + result.message[i].Name + "</a></td>" +
                                      "<td>" + result.message[i].DateofBaptismStr + "</td>" +
                                      "<td>" + result.message[i].PlaceofBaptism + "</td>" +
                                      "<td>" + result.message[i].DateofConfirmationStr + "</td>" +
                                      "<td>" + result.message[i].PlaceofConfirmation + "</td>" +
                                      "<td>" + result.message[i].GodFather + "</td>" +
                                      "<td>" + result.message[i].GodMother + "</td>" +
                                      "<td>" + result.message[i].MinisterofConfirmation + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditViewItem(this)'><i class='fa fa-edit'> </i></a>/ <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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



function OnFullViewItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewConfirmation?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}

function PayCertificateBill(Id) {
    debugger
    //var Registernos = decodeSymbols(Registerno)
    //console.log(Id)
    //$("#FamilyId").val(Id);

    $('#StringIdForOtherTypeBil').val(Id);
    var churchName = $("#ddChruchName").val();
    $('#ChurchName1').val(churchName);
    //window.location.href = "ViewCertificates?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;

}
function OnViewPreCertBaptismItem(ctr) {
    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $("#ddChruchName").val();
    window.location.href = "ViewPreCertificates?Id=" + regBaptismNo + "&C=" + churchName;
}
function OnCertItem(NestId) {

    //var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "ViewCertConfirmation?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}

function OnEditViewItem(NestId) {
    debugger
    //var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditConfirmation?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}


function OnDeleteChurchById(id) {
    debugger;
    var chruchName = $("#ddChruchName").val();
    var Id = id;

    if (confirm("Are you sure you want to delete this?")) {

        $.ajax({
            type: 'POST',
            url: 'DeleteConfirmationDetailsByID',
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
                                      "<td><a href='javascript:;' onclick='OnFullViewItem(this)'>" + result.message[i].Name + "</a></td>" +
                                      "<td>" + result.message[i].DateofBaptismStr + "</td>" +
                                      "<td>" + result.message[i].PlaceofBaptism + "</td>" +
                                      "<td>" + result.message[i].DateofConfirmationStr + "</td>" +
                                      "<td>" + result.message[i].PlaceofConfirmation + "</td>" +
                                      "<td>" + result.message[i].GodFather + "</td>" +
                                      "<td>" + result.message[i].GodMother + "</td>" +
                                      "<td>" + result.message[i].MinisterofConfirmation + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditViewItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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