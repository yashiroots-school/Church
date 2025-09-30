function OnAddNewCongregation() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var CommunityName = $("#ddComunity").val();
    var PrefixName = $("#ddPrefix").val();
    var Name = $("#txtName").val();
    var PhoneNo = $("#txtPhoneNo").val();

    var baptismViewModelObj = {
        ChruchName: ChruchName,
        CommunityName: CommunityName,
        PrefixName: PrefixName,
        Name: Name,
        PhoneNo: PhoneNo        
    };



    $.ajax({
        type: 'POST',
        url: 'SaveNewCogregation',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{vocatonViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddCongregation";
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
   // $('#example').DataTable();
    var d = getParameterByName("Id");
    if(d != null)
    {
        alert(d);
    }
    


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

function OnSearchCongraretionnByName()
{
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtName").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetCongregationModuleByName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: No }),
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
                                      "<td>" + result.message[i].CommunityName + "</td>" +
                                      "<td>" + result.message[i].Name + "</td>" +
                                      "<td>" + result.message[i].PhoneNo + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnEditCongrerationItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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

function OnSearchCongraretionnByCommunity() {
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtCongregation").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetCongregationModuleByCommunity',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: No }),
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
                                      "<td>" + result.message[i].CommunityName + "</td>" +
                                      "<td>" + result.message[i].Name + "</td>" +
                                      "<td>" + result.message[i].PhoneNo + "</td>" +                                    
                                      "<td><a href='javascript:;' onclick='OnEditCongrerationItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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
    else {
        alert("Please select atleast one Collage Name");
    }

}


function OnEditCongrerationItem(ctr)
{
   
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditCongregation?Id=" + NestId + "&C=" + $("#ddChruchName").val();
     

}

