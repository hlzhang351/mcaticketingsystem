$(document).ready(function () {
    $("#usersTarget").on("change", function () {
        alert("Test is usign JavaScript");
        DisplayCheckBoxList();

        //$listCurrentRoles = $("#rolesTarget");
        //$.ajax(
        //    {
        //        url: "GetCurrentRoles",
        //        type: "GET",
        //        dataType: "json",
        //        data: { id: $("#usersTarget").val() },
        //        success: function (data) {
        //            $listCurrentRoles.empty();
        //            $.each(data, function () {
        //                $listCurrentRoles.append('<input type="checkbox" name="userRoles" value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
        //            });
        //        },
        //        error: function () {
        //            alert("Data not received");
        //        }
        //    });

        //$listAvailableRoles = $("#availableRolesTarget");
        //$.ajax(
        //    {
        //        url: "GetAvailableRoles",
        //        type: "GET",
        //        dataType: "json",
        //        data: { id: $("#usersTarget").val() },
        //        success: function (data) {
        //            $listAvailableRoles.empty();
        //            $.each(data, function () {
        //                $listAvailableRoles.append('<input type="checkbox" name="availableRoles" value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
        //            });
        //        },
        //        error: function () {
        //            alert("Data not received");
        //        }
        //    });

    });
});

function DisplayCheckBoxList() {

    $listCurrentRoles = $("#rolesTarget");
    $.ajax(
        {
            url: "GetCurrentRoles",
            type: "GET",
            dataType: "json",
            data: { id: $("#usersTarget").val() },
            success: function (data) {
                $listCurrentRoles.empty();
                $.each(data, function () {
                    alert(this.Name);
                    $listCurrentRoles.append('<input type="checkbox" name="userRoles" value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
                });
            },
            error: function () {
                alert("Data not received");
            }
        });

    $listAvailableRoles = $("#availableRolesTarget");
    $.ajax(
        {
            url: "GetAvailableRoles",
            type: "GET",
            dataType: "json",
            data: { id: $("#usersTarget").val() },
            success: function (data) {
                $listAvailableRoles.empty();
                $.each(data, function () {
                    $listAvailableRoles.append('<input type="checkbox" name="availableRoles" value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
                });
            },
            error: function () {
                alert("Data not received");
            }
        });
}

function GetListBoxData(inputUrl, checkBoxName, rolesTarget) {

    $listRoles = $(rolesTarget);
    $.ajax(
        {
            url: inputUrl,
            type: "GET",
            dataType: "json",
            data: { id: $("#usersTarget").val() },
            success: function (data) {
                $listRoles.empty();
                $.each(data, function () {
                    var appendString = '<input type="checkbox" name=" ';
                    appendString.append()
                    listRoles.append('<input type="checkbox" name=" ' + checkBoxName + ' " value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
                });
            },
            error: function () {
                alert("Data not received");
            }
        });
}