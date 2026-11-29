
import Button from 'react-bootstrap/Button';
import Modal from 'react-bootstrap/Modal';
import { useRef } from 'react';
import html2pdf from "html2pdf.js";
import { dateFormatBg } from "../services/dateFormatBg";
import useAgeFromEGN from '../hooks/useAgeFromEGN';

// eslint-disable-next-line react/prop-types
function PrintRecipeModal({ showModalRecipe, showmPr, dataPrint }) {

    const pdfRef = useRef();

    // Защита при липсващи данни
    const patient = dataPrint?._patientId || {};
    const doctor = dataPrint?._doctorId || {};
    const medicament = dataPrint?._medicamentId || {};

    const egn = patient.egn || "";

    const age = useAgeFromEGN(egn);

    const generatePdf = () => {
        const element = pdfRef.current;

        if (!element) return;

        html2pdf().from(element).save();
    };

    const handleClose = () => {
        showmPr(false);
    };

    return (
        <Modal show={showModalRecipe} onHide={handleClose}>
            <Modal.Header closeButton>
                <Modal.Title>Принтирай рецепта</Modal.Title>
            </Modal.Header>

            <Modal.Body>
                <div ref={pdfRef}>
                    <div className="float-left w-100 mt-1" style={{ fontSize: "1rem" }}>
                        <div
                            className="float-left border border-dark"
                            style={{ width: "450px", height: "890px" }}
                        >
                            <div className="float-left w-100 p-2 pl-3 border-bottom border-dark">
                                <div className="float-left">
                                    <div className="mt-2" style={{ marginLeft: "5px" }}>
                                        <b>Медицински специалист: {doctor.name || ""}</b>
                                    </div>

                                    <div className="mt-1" style={{ marginLeft: "5px" }}>
                                        <b>УИН: {doctor.uin || ""}</b>
                                    </div>

                                    <div className="mt-1" style={{ marginLeft: "5px" }}>
                                        <b>ЛЗ: 675423456</b>
                                    </div>

                                    <div className="mt-1" style={{ marginLeft: "5px" }}>
                                        <b>Адрес: {doctor.address || ""}</b>
                                    </div>

                                    <div className="mt-1" style={{ marginLeft: "5px" }}>
                                        <b>Дата: {dataPrint?.date ? dateFormatBg(dataPrint.date) : ""}</b>
                                    </div>
                                </div>
                            </div>

                            <div className="float-left w-100 pl-3 border-bottom border-dark">
                                <div style={{ marginLeft: "10px" }}>
                                    <b>Отпускане: {dataPrint?.exec || ""}</b>
                                </div>
                            </div>

                            <div
                                className="float-left w-100 pl-3 border-bottom border-dark"
                                style={{ height: "160px" }}
                            >
                                <div style={{ marginLeft: "10px" }}>
                                    <b>Rp.</b>
                                </div>

                                <div className="mt-2" style={{ marginLeft: "10px" }}>
                                    <b>{medicament.name || ""}</b>
                                </div>

                                <div className="mt-2" style={{ marginLeft: "10px" }}>
                                    <b>{dataPrint?.medText || ""}</b>
                                </div>
                            </div>

                            <div
                                className="float-left w-100 pl-3 border-bottom border-dark"
                                style={{ height: "160px" }}
                            >
                                <div style={{ marginLeft: "10px" }}>
                                    <b>Rp.</b>
                                </div>
                                <p style={{ textAlign: "center", fontSize: "80px" }}>Z</p>
                            </div>

                            <div
                                className="float-left w-100 pl-3 border-bottom border-dark"
                                style={{ height: "160px" }}
                            >
                                <div style={{ marginLeft: "10px" }}>
                                    <b>Rp.</b>
                                </div>
                                <p style={{ textAlign: "center", fontSize: "80px" }}>Z</p>
                            </div>

                            <div className="float-left w-100 pl-3 mt-2" style={{ height: "200px" }}>

                                <div className="mt-3" style={{ marginLeft: "5px" }}>
                                    <b>Медицински специалист:..........................................</b>
                                </div>

                                <span style={{ marginLeft: "230px" }}>
                                    подпис и печат
                                </span>

                                <div className="mt-3" style={{ marginLeft: "5px" }}>
                                    <b>Пациент: {patient.name || ""}</b>
                                </div>

                                <div className="mt-2" style={{ marginLeft: "5px" }}>
                                    <b>ЕГН: {egn}</b>
                                </div>

                                <div className="mt-2" style={{ marginLeft: "5px" }}>
                                    <b>Възраст: {age || ""}</b>
                                </div>

                                <div className="mt-2 mb-5" style={{ marginLeft: "5px" }}>
                                    <b>Адрес: {patient.address || ""}</b>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </Modal.Body>

            <Modal.Footer>
                <Button variant="secondary" onClick={handleClose}>
                    Отказ
                </Button>

                <Button variant="primary" onClick={generatePdf}>
                    Принтирай
                </Button>
            </Modal.Footer>
        </Modal>
    );
}

export default PrintRecipeModal;
