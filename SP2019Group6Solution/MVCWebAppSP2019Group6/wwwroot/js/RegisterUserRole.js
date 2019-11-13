$(document).ready(function () {
    $('MCAGroup').hide();

    $('#userRole').change(function () {
        if ($(this).val() == 'IT') {
            $('#MCAGroup').show();
        }
        else {
            $('#MCAGroup').hide();
        }
    });
});