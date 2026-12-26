// SPDX-License-Identifier: MIT
import QtQuick
import QtQuick.Controls as C
import QtQuick.Layouts

ColumnLayout {
    id: root
    property var client: null
    property bool playlist: false
    property bool playbackEnabled: false
    signal playRequested()
    property string selectedFile: ""
    property bool refreshing: false
    property bool initialized: false
    Component.onCompleted: initialized = true
    readonly property string typedName: choices.editText
    readonly property string prepared: client ?
        (playlist ? client.preparedPlaylist : client.preparedScene) : ""
    readonly property bool available: !!client &&
        (playlist ? client.playlistAvailable : client.sceneAvailable)

    function displayName(file) {
        return file.replace(/\.(scn|pl)$/i, "")
    }
    function selectionHint() {
        if (!client || !client.catalogueFresh)
            return "Show catalogue unavailable or stale"
        if (!initialized || !typedName.length)
            return "Select a show or enter its exact name"
        if (!selectedFile || selectedFile !== prepared)
            return "Press Enter to prepare this name, or Play to start it."
        return available ? "" : "Prepared show is not in the visible catalogue"
    }
    function selectFile(file) {
        selectedFile = file
        choices.editText = displayName(file)
    }
    function prepare() {
        if (!client)
            return
        // Keep a selected row's exact filename even when two display names match.
        var name = selectedFile.length > 0 && choices.editText === displayName(selectedFile) ?
            selectedFile : choices.editText
        if (playlist) client.preparePlaylist(name)
        else client.prepareScene(name)
        selectFile(prepared)
    }
    function refreshChoices() {
        if (!choices)
            return
        // Qt resets ComboBox's current row when its model changes. Preserve the
        // user's text explicitly and never choose a replacement by array index.
        var text = choices.editText
        var files = client ? (playlist ? client.playlists : client.scenes) : []
        var entries = []
        for (var index = 0; index < files.length; ++index)
            entries.push({label: displayName(files[index]), file: files[index]})
        refreshing = true
        choices.model = entries
        choices.currentIndex = -1
        choices.editText = text
        refreshing = false
    }
    onClientChanged: {
        refreshChoices()
        if (choices)
            selectFile(client ? (playlist ? client.preparedPlaylist : client.preparedScene) : "")
    }
    onPreparedChanged: {
        if (choices && !choices.activeFocus &&
            (!choices.contentItem || !choices.contentItem.activeFocus))
            selectFile(prepared)
    }
    Connections {
        target: root.client
        function onCatalogueChanged() { root.refreshChoices() }
    }
    GridLayout {
        id: controls
        Layout.fillWidth: true
        // Keep both actions beside the name, or together below it in a sidebar.
        columns: root.width >= 410 ? 3 : root.width >= 210 ? 2 : 1
        C.ComboBox {
            id: choices
            objectName: root.playlist ? "pixlitePlaylistChoices" : "pixliteSceneChoices"
            Layout.fillWidth: true
            Layout.columnSpan: controls.columns === 2 ? 2 : 1
            editable: true
            textRole: "label"
            valueRole: "file"
            Accessible.name: root.playlist ? "Playlist" : "Scene"
            currentIndex: -1
            enabled: !!root.client
            selectTextByMouse: true
            delegate: C.ItemDelegate {
                id: entry
                width: choices.width
                text: modelData.label
                highlighted: choices.highlightedIndex === index
                contentItem: C.Label {
                    text: entry.text
                    textFormat: Text.PlainText
                    wrapMode: Text.WrapAnywhere
                    verticalAlignment: Text.AlignVCenter
                }
            }
            onEditTextChanged: {
                if (!root.refreshing && editText !== root.displayName(root.selectedFile))
                    root.selectedFile = ""
            }
            onActivated: { root.selectFile(currentValue); root.prepare() }
            onAccepted: root.prepare()
            Component.onCompleted: { root.refreshChoices(); root.selectFile(root.prepared) }
        }
        C.Button {
            text: "Prepare"
            Layout.fillWidth: controls.columns < 3
            Accessible.name: root.playlist ? "Prepare playlist" : "Prepare scene"
            enabled: !!root.client
            onClicked: root.prepare()
        }
        C.Button {
            objectName: root.playlist ? "pixlitePlayPlaylist" : "pixlitePlayScene"
            text: root.playlist ? "Play playlist" : "Play scene"
            Layout.fillWidth: controls.columns < 3
            enabled: root.playbackEnabled && root.typedName.length > 0
            onClicked: root.playRequested()
        }
    }
    C.Label {
        textFormat: Text.PlainText
        visible: root.prepared.length > 0
        text: "Prepared: " + root.displayName(root.prepared)
        wrapMode: Text.Wrap
        Layout.fillWidth: true
    }
    C.Label {
        objectName: "pixliteSelectionHint"
        text: root.selectionHint()
        visible: text.length > 0
        wrapMode: Text.Wrap
        Layout.fillWidth: true
    }
}
