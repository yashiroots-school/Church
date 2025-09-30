function OnAddNewHolyCommunion() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var CommunityName = $("#ddCommunity").val();
    var FromYear = "";
    if ($("#txtFromYr").val() != "") {
        FromYear = new Date($("#txtFromYr").val());
    }
    else {
        FromYear = "";
    }

    var ToYear = "";
    if ($("#txtToYear").val() != "") {
        ToYear = new Date($("#txtToYear").val());
    }
    else {
        ToYear = "";
    }
    var Name = $("#txtName").val();
    var Surname = $("#txtSurName").val();
    var Phoneno = $("#txtPhoneNo").val();
    var Designation = $("#txtDesignation").val();
    var Mailid = $("#txtMailId").val();
    var MemberID = $("#txtMemberID").val();
   

    var holyCommunionmViewModelObj = {
        ChruchName: ChruchName,
        CommunityName: CommunityName,
        MemberID: MemberID,
        Name: Name,
        Surname: Surname,
        FromYear: FromYear,
        ToYear: ToYear,
        Phoneno: Phoneno,
        Mailid: Mailid,
        Designation: Designation
    };



    $.ajax({
        type: 'POST',
        url: 'SaveNewCommunity',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{holyCommunionmViewModel:" + JSON.stringify(holyCommunionmViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddCommunity";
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
    $(".datepicker").datepicker();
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

function OnSearchCommunityByDesignation()
{
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtDesignation").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetCommunityDetailsByName',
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
                                      "<td>" + result.message[i].CommunityName + "</td>" +
                                      "<td>" + result.message[i].FromDate + "</td>" +
                                      "<td>" + result.message[i].ToDate + "</td>" +
                                      "<td>" + result.message[i].Designation + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnEditCommunityItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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

function OnEditCommunityItem(ctr)
{
   
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditCommunity?Id=" + NestId + "&C=" + $("#ddChruchName").val();
     

}


function OnFullViewItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewDetails?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}