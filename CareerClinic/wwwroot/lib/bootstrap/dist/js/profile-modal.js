export function show(element) {
    const Modal = window.bootstrap?.Modal;

    if (!Modal) {
        throw new Error("Bootstrap Modal is not loaded.");
    }

    Modal.getOrCreateInstance(element).show();
}

export function hide(element) {
    const Modal = window.bootstrap?.Modal;

    if (!Modal) {
        return;
    }

    Modal.getInstance(element)?.hide();
}