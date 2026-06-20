window.addEventListener("DOMContentLoaded", function () {
    var textareas = document.querySelectorAll("textarea.rich-editor");

    Array.prototype.forEach.call(textareas, function (textarea) {
        var wrapper = document.createElement("div");
        wrapper.className = "editor-wrapper";

        var toolbar = document.createElement("div");
        toolbar.className = "editor-toolbar";

        var editor = document.createElement("div");
        editor.className = "editor-area";
        editor.contentEditable = "true";
        editor.innerHTML = textarea.value || "";

        addButton(toolbar, "B", "bold");
        addButton(toolbar, "I", "italic");
        addButton(toolbar, "U", "underline");
        addButton(toolbar, "Liste", "insertUnorderedList");
        addButton(toolbar, "Bağlantı", "createLink");
        addButton(toolbar, "Temizle", "removeFormat");

        textarea.style.display = "none";
        textarea.parentNode.insertBefore(wrapper, textarea.nextSibling);
        wrapper.appendChild(toolbar);
        wrapper.appendChild(editor);

        var form = textarea.closest("form");
        if (form) {
            form.addEventListener("submit", function () {
                textarea.value = editor.innerHTML;
            });
        }

        editor.addEventListener("blur", function () {
            textarea.value = editor.innerHTML;
        });
    });

    function addButton(toolbar, text, command) {
        var button = document.createElement("button");
        button.type = "button";
        button.textContent = text;

        button.addEventListener("click", function () {
            if (command === "createLink") {
                var url = window.prompt("Bağlantı adresi:");
                if (url) {
                    document.execCommand(command, false, url);
                }
            } else {
                document.execCommand(command, false, null);
            }
        });

        toolbar.appendChild(button);
    }
});
