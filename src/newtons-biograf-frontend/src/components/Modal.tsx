import { ReactNode, useEffect } from "react";

interface ModalProps {
    show: boolean;
    title: string;
    onClose: () => void;
    children: ReactNode;
    footer?: ReactNode;
    size?: "sm" | "lg";
}

// Bootstrap modal markup controlled by React state (instead of Bootstrap's JS API),
// so opening/closing follows the component's props.
export default function Modal({ show, title, onClose, children, footer, size }: ModalProps) {
    useEffect(() => {
        if (!show) return;

        const handleKeyDown = (e: KeyboardEvent) => {
            if (e.key === "Escape") onClose();
        };
        document.addEventListener("keydown", handleKeyDown);
        document.body.classList.add("modal-open");

        return () => {
            document.removeEventListener("keydown", handleKeyDown);
            document.body.classList.remove("modal-open");
        };
    }, [show, onClose]);

    if (!show) return null;

    return (
        <>
            <div
                className="modal fade show d-block"
                tabIndex={-1}
                role="dialog"
                aria-modal="true"
                aria-labelledby="modal-title"
                onMouseDown={(e) => {
                    if (e.target === e.currentTarget) onClose();
                }}
            >
                <div className={`modal-dialog modal-dialog-centered modal-dialog-scrollable ${size ? `modal-${size}` : ""}`}>
                    <div className="modal-content nb-modal">
                        <div className="modal-header">
                            <h2 className="modal-title fs-5" id="modal-title">{title}</h2>
                            <button type="button" className="btn-close" aria-label="Close" onClick={onClose}></button>
                        </div>
                        <div className="modal-body">{children}</div>
                        {footer && <div className="modal-footer">{footer}</div>}
                    </div>
                </div>
            </div>
            <div className="modal-backdrop fade show"></div>
        </>
    );
}
