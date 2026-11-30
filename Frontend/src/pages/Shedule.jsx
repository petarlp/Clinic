import * as shedulesService from "../services/shedulesService";
import * as doctorsService from "../services/doctorsService";
import * as patientsService from "../services/patientsService";
import { dateFormatBgHour } from "../services/dateFormatBgHour";
import { useEffect, useState } from "react";

import CreateEditSheduleModal from "../components/CreateEditSheduleModal";
import Button from "react-bootstrap/Button";
import Swal from "sweetalert2";

export default function Shedule() {
    const [shedules, setShedules] = useState([]);
    const [patients, setPatients] = useState([]);
    const [doctors, setDoctors] = useState([]);

    const [showModal, setShowModal] = useState(false);
    const [editIndex, setEditIndex] = useState(null);
    const [editId, setEditId] = useState(null);

    const emptyForm = {
        date: "",
        patientId: "",
        doctorId: "",
        notes: ""
    };

    const [formData, setFormData] = useState(emptyForm);

    const loadSchedules = async () => {
        try {
            const result = await shedulesService.getAll();
            setShedules(result);
        } catch (err) {
            console.log(err);
            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: err.message || "Грешка при зареждане на графиците."
            });
        }
    };

    useEffect(() => {
        loadSchedules();

        patientsService.getAll()
            .then(result => setPatients(result))
            .catch(err => {
                console.log(err);
                Swal.fire({
                    icon: "error",
                    title: "Грешка",
                    text: err.message || "Грешка при зареждане на пациентите."
                });
            });

        doctorsService.getAll()
            .then(result => setDoctors(result))
            .catch(err => {
                console.log(err);
                Swal.fire({
                    icon: "error",
                    title: "Грешка",
                    text: err.message || "Грешка при зареждане на лекарите."
                });
            });
    }, []);

    const showm = (val) => {
        setShowModal(val);
    };

    const addShedule = () => {
        setFormData({ ...emptyForm });
        setEditIndex(null);
        setEditId(null);
        setShowModal(true);
    };

    const editRecord = (id, index) => {
        const selectedData = shedules[index];

        setFormData({
            date: selectedData.date,
            patientId: String(selectedData.patientId),
            doctorId: String(selectedData.doctorId),
            notes: selectedData.notes || ""
        });

        setShowModal(true);
        setEditIndex(index);
        setEditId(id);
    };

    const handleAddOrEdit = async () => {
        try {
            const data = {
                date: formData.date,
                patientId: Number(formData.patientId),
                doctorId: Number(formData.doctorId),
                notes: formData.notes || null
            };

            if (editIndex !== null) {
                await shedulesService.update(editId, data);
            } else {
                await shedulesService.create(data);
            }

            await loadSchedules();

            setFormData({ ...emptyForm });
            setEditIndex(null);
            setEditId(null);
            setShowModal(false);

            Swal.fire({
                icon: "success",
                title: "Успешно",
                text: editIndex !== null
                    ? "Графикът е редактиран."
                    : "Часът е записан."
            });
        } catch (err) {
            console.log(err);
            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: err.message || "Неуспешно записване."
            });
        }
    };

    const handleDelete = (id) => {
        Swal.fire({
            title: "Изтриване на запис!",
            text: "Сигурни ли сте?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Да, изтриване"
        }).then(async (result) => {
            if (result.isConfirmed) {
                try {
                    await shedulesService.del(id);
                    await loadSchedules();

                    Swal.fire({
                        title: "Изтриване!",
                        text: "Избраният запис беше изтрит.",
                        icon: "success"
                    });
                } catch (err) {
                    Swal.fire({
                        icon: "error",
                        title: "Грешка",
                        text: err.message || "Неуспешно изтриване."
                    });
                }
            }
        });
    };

    return (
        <main id="main" className="main">
            <div className="pagetitle">
                <h1>Запазени часове</h1>
                <nav>
                    <ol className="breadcrumb">
                        <li className="breadcrumb-item">
                            <a href="index.html">Начало</a>
                        </li>
                        <li className="breadcrumb-item active">
                            Запис на час
                        </li>
                    </ol>
                </nav>
            </div>

            <section className="section doctors">
                <div className="card">
                    <div className="card-body">
                        <div className="mt-3">
                            <table className="table table-striped table-hover w-100">
                                <thead>
                                    <tr>
                                        <th>#</th>
                                        <th>Дата</th>
                                        <th>Пациент</th>
                                        <th>Доктор</th>
                                        <th>Забележки</th>
                                        <th>Действия</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {shedules.map((slist, index) => (
                                        <tr key={slist.id}>
                                            <td>{index + 1}</td>
                                            <td>{dateFormatBgHour(slist.date)}</td>
                                            <td>{slist.patientName}</td>
                                            <td>{slist.doctorName}</td>
                                            <td>{slist.notes}</td>
                                            <td>
                                                <i
                                                    className="bi bi-pencil-square edit_but"
                                                    onClick={() => editRecord(slist.id, index)}
                                                ></i>
                                                <i
                                                    className="bi bi-x-square del_but"
                                                    onClick={() => handleDelete(slist.id)}
                                                ></i>
                                            </td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </section>

            <CreateEditSheduleModal
                showModal={showModal}
                showm={showm}
                editIndex={editIndex}
                formData={formData}
                setFormData={setFormData}
                handleAddOrEdit={handleAddOrEdit}
                patients={patients}
                doctors={doctors}
            />

            <Button variant="primary" onClick={addShedule}>
                Запази нов час
            </Button>
        </main>
    );
}
