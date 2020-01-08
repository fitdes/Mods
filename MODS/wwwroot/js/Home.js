function onPageLoad(accessLevel) {
    buildHTML(accessLevel)
    //renderHTML();
}

function buildHTML(accessLevel) {
    
}

function renderHTML() {
    var div = document.createElement('div');
    div.id = 'HomeDiv';
    div.innerHTML = html;
    document.getElementById('container').appendChild(div);
}