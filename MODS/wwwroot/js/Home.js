function onLoad() {
    getAccessLevel();
    
    //renderHTML();
}

function getAccessLevel() {
    var pathname = window.location.pathname;
    var handler = "?handler=GetAccessLevel";
    var actionpath = pathname + handler;
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: 'POST',
        url: actionpath,
        dataType: 'text',
        success: function (accessLevel) {
            buildHTML(accessLevel);
        },
        error: function () {
            alert("AJAX request failed. Contact support");
        }
    })
}

function buildHTML() {
    
}

function renderHTML() {
    var div = document.createElement('div');
    div.id = 'HomeDiv';
    div.innerHTML = html;
    document.getElementById('container').appendChild(div);
}