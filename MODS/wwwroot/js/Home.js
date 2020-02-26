function onPageLoad(accessLevel) {
    buildHTML(accessLevel)
}

function buildHTML(accessLevel) {
    var pathname = window.location.pathname;
    var handler = "?handler=BuildHTML";
    var actionpath = pathname + handler;
    $.ajax({
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        dataType: 'json',
        data: {
            accessLevel: accessLevel
        },
        success: function (data) {
            renderHTML(data);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function renderHTML(html) {
    var div = document.createElement('div');
    div.id = 'HomeDiv';
    div.innerHTML = html;
    document.getElementById('container').appendChild(div);

    //$(".tileMenuDiv").sortable({
    //    handle: '.tileMenuLink',
    //    items: '.tileMenuImageDiv',
    //    cancel: ''
    //});
}