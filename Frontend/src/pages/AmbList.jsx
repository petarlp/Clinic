
import { useEffect, useState } from "react";
import * as alistsService from "../services/alistsService";
import * as mkbService from "../services/mkbService";
import * as doctorsService from "../services/doctorsService";
import * as patientsService from "../services/patientsService";

import { dateFormatBg } from "../services/dateFormatBg";
import CreateEditAlistsModal from "../components/CreateEditAlistsModal";

import Button from "react-bootstrap/Button";
import Table from "react-bootstrap/Table";
import Swal from "sweetalert2";

export default function AmbList() {
    const [alists, setAlists] = useState([]);
    const [patients, setPatients] = useState([]);
    const [doctors, setDoctors] = useState([]);
    const [mkbs, setMkbs] = useState([]);

    const [showModal, setShowModal] = useState(false);
    const [editId, setEditId] = useState(null);

    const emptyForm = {
        date: "",
        patientId: "",
        doctorId: "",
        mkbId: "",
        mainDiagnose: "",
        medHistory: "",
        objState: "",
        medResearch: "",
        teraphy: "",
    };

    const [formData, setFormData] = useState(emptyForm);

    const loadData = async () => {
        try {
            const [alistsResult, patientsResult, doctorsResult, mkbsResult] =
                await Promise.all([
                    alistsService.getAll(),
                    patientsService.getAll(),
                    doctorsService.getAll(),
                    mkbService.getAll(),
                ]);

            setAlists(alistsResult);
            setPatients(patientsResult);
            setDoctors(doctorsResult);
            setMkbs(mkbsResult);
        } catch (error) {
            console.error("LOAD AMBULATORY LISTS ERROR:", error);

            Swal.fire(
                "Грешка",
                "Неуспешно зареждане на данните.",
                "error"
            );
        }
    };

    useEffect(() => {
        loadData();
    }, []);

    const handleAdd = () => {
        setEditId(null);
        setFormData({ ...emptyForm });
        setShowModal(true);
    };

    const handleEdit = (alist) => {
        setEditId(alist.id);

        setFormData({
            date: alist.date ? alist.date.substring(0, 10) : "",
            patientId: String(alist.patientId),
            doctorId: String(alist.doctorId),
            mkbId: String(alist.mkbId),
            mainDiagnose: alist.mainDiagnose || "",
            medHistory: alist.medHistory || "",
            objState: alist.objState || "",
            medResearch: alist.medResearch || "",
            teraphy: alist.teraphy || "",
        });

        setShowModal(true);
    };

    const handleAddOrEdit = async () => {
        try {
            const data = {
                ...formData,
                patientId: Number(formData.patientId),
                doctorId: Number(formData.doctorId),
                mkbId: Number(formData.mkbId),
            };

            if (editId !== null) {
                await alistsService.update(editId, data);

                Swal.fire(
                    "Успешно!",
                    "Амбулаторният лист е редактиран.",
                    "success"
                );
            } else {
                await alistsService.create(data);

                Swal.fire(
                    "Успешно!",
                    "Амбулаторният лист е добавен.",
                    "success"
                );
            }

            setShowModal(false);
            setFormData({ ...emptyForm });
            setEditId(null);

            await loadData();
        } catch (error) {
            console.error("SAVE AMBULATORY LIST ERROR:", error);

            const message =
                typeof error === "string"
                    ? error
                    : error?.message || "Неуспешно записване.";

            Swal.fire("Грешка", message, "error");
        }
    };

    const handleDelete = async (id) => {
        const result = await Swal.fire({
            title: "Сигурни ли сте?",
            text: "Амбулаторният лист ще бъде изтрит.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Да, изтрий",
            cancelButtonText: "Отказ",
        });

        if (!result.isConfirmed) return;

        try {
            await alistsService.del(id);

            setAlists((current) =>
                current.filter((alist) => alist.id !== id)
            );

            Swal.fire(
                "Изтрит!",
                "Амбулаторният лист е изтрит.",
                "success"
            );
        } catch (error) {
            console.error("DELETE AMBULATORY LIST ERROR:", error);

            Swal.fire(
                "Грешка",
                "Неуспешно изтриване.",
                "error"
            );
        }
    };

    return (
        // <div className="container-fluid">
        //     <div className="d-flex justify-content-between align-items-center mb-3">
        //         <h2>Амбулаторни листи</h2>

        //         <Button variant="primary" onClick={handleAdd}>
        //             Добави амбулаторен лист
        //         </Button>
        //     </div>

         <main id="main" className="main">

            <div className="pagetitle">
                <h1>Амбулаторни листи</h1>

                <nav>
                    <ol className="breadcrumb">
                        <li className="breadcrumb-item">
                            <a href="/">Начало</a>
                        </li>
                        <li className="breadcrumb-item active">
                            Амбулаторни листи
                        </li>
                    </ol>
                </nav>
            </div>

            <section className="section alist">
                <div className="card">
                    <div className="card-body">

                        

                        <Table striped bordered hover responsive>
                            <thead>
                                <tr>
                                    <th>Дата</th>
                                    <th>Пациент</th>
                                    <th>Лекар</th>
                                    {/* <th>МКБ</th> */}
                                    <th>Диагноза</th>
                                    <th>Анамнеза</th>
                                    <th>Състояние</th>
                                    <th>Изследвания</th>
                                    <th>Терапия</th>
                                    <th>Действия</th>
                                </tr>
                            </thead>

                            <tbody>
                                {alists.map((alist) => (
                                    <tr key={alist.id}>
                                        <td>{dateFormatBg(alist.date)}</td>
                                        <td>{alist.patientName}</td>
                                        <td>{alist.doctorName}</td>
                                        {/* <td>
                                            {alist.mkbCode} - {alist.mkbText}
                                        </td> */}
                                        <td>{alist.mainDiagnose}</td>
                                        <td>{alist.medHistory}</td>
                                        <td>{alist.objState}</td>
                                        <td>{alist.medResearch}</td>
                                        <td>{alist.teraphy}</td>
                                        <td>
                                            <Button
                                                variant="warning"
                                                size="sm"
                                                className="me-2"
                                                onClick={() => handleEdit(alist)}
                                            >
                                                Редакция
                                            </Button>

                                            <Button
                                                variant="danger"
                                                size="sm"
                                                onClick={() => handleDelete(alist.id)}
                                            >
                                                Изтрий
                                            </Button>
                                        </td>
                                    </tr>
                                ))}

                                {alists.length === 0 && (
                                    <tr>
                                        <td colSpan="10" className="text-center">
                                            Няма въведени амбулаторни листи.
                                        </td>
                                    </tr>
                                )}
                            </tbody>
                        </Table>

                        <Button variant="primary" onClick={handleAdd}>
                            Добави амбулаторен лист
                        </Button>

                        <CreateEditAlistsModal
                            showModal={showModal}
                            showm={setShowModal}
                            editIndex={editId}
                            formData={formData}
                            setFormData={setFormData}
                            handleAddOrEdit={handleAddOrEdit}
                            patients={patients}
                            doctors={doctors}
                            mkbs={mkbs}
                        />

                    </div>
                </div>
            </section>
        </main>
        
    );
}
