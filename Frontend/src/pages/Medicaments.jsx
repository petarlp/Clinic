
import * as medicamentsService from "../services/medicamentsService";
import { useEffect, useState } from "react";
import CreateEditMedicamentsModal from "../components/CreateEditMedicamentsModal";
import Button from "react-bootstrap/Button";
import Swal from "sweetalert2";

export default function Medicaments() {
    const [medicaments, setMedicaments] = useState([]);
    const [showModal, setShowModal] = useState(false);
    const [editIndex, setEditIndex] = useState(null);
    const [editId, setEditId] = useState(null);

    const [formData, setFormData] = useState({
        name: ""
    });

    const loadMedicaments = async () => {
        try {
            const result = await medicamentsService.getAll();
            setMedicaments(result);
        } catch (err) {
            console.error(err);
            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: "Неуспешно зареждане на лекарствата."
            });
        }
    };

    useEffect(() => {
        loadMedicaments();
    }, []);

    const showm = (value) => setShowModal(value);

    const addMedicaments = () => {
        setFormData({ name: "" });
        setEditIndex(null);
        setEditId(null);
        setShowModal(true);
    };

    const editRecord = (medicament, index) => {
        setFormData({
            name: medicament.name
        });

        setEditIndex(index);
        setEditId(medicament.id);
        setShowModal(true);
    };

    const handleAddOrEdit = async () => {
        try {
            if (editId !== null) {
                await medicamentsService.update(editId, formData);

                Swal.fire({
                    icon: "success",
                    title: "Успех",
                    text: "Лекарството е редактирано."
                });
            } else {
                await medicamentsService.create(formData);

                Swal.fire({
                    icon: "success",
                    title: "Успех",
                    text: "Лекарството е добавено."
                });
            }

            setShowModal(false);
            setFormData({ name: "" });
            setEditIndex(null);
            setEditId(null);

            await loadMedicaments();
        } catch (err) {
            console.error(err);
            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: err.message || "Възникна грешка."
            });
        }
    };

    const handleDelete = async (id) => {
        const result = await Swal.fire({
            title: "Изтриване на лекарство!",
            text: "Сигурни ли сте?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Да, изтриване",
            cancelButtonText: "Отказ"
        });

        if (!result.isConfirmed) return;

        try {
            await medicamentsService.del(id);
            await loadMedicaments();

            Swal.fire({
                title: "Изтрито!",
                text: "Лекарството беше изтрито.",
                icon: "success"
            });
        } catch (err) {
            console.error(err);
            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: err.message || "Неуспешно изтриване."
            });
        }
    };

    return (
        <main id="main" className="main">
            <div className="pagetitle">
                <h1>Списък лекарства</h1>
                <nav>
                    <ol className="breadcrumb">
                        <li className="breadcrumb-item">Начало</li>
                        <li className="breadcrumb-item active">Лекарства</li>
                    </ol>
                </nav>
            </div>

            <section className="section">
                <div className="card">
                    <div className="card-body">
                        <div className="mt-3">
                            <table className="table table-striped table-hover w-100">
                                <thead>
                                    <tr>
                                        <th>#</th>
                                        <th>Наименование</th>
                                        <th>Действия</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {medicaments.map((med, index) => (
                                        <tr key={med.id}>
                                            <td>{index + 1}</td>
                                            <td>{med.name}</td>
                                            <td>
                                                <i
                                                    className="bi bi-pencil-square edit_but"
                                                    onClick={() => editRecord(med, index)}
                                                />
                                                {" "}
                                                <i
                                                    className="bi bi-x-square del_but"
                                                    onClick={() => handleDelete(med.id)}
                                                />
                                            </td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </section>

            <CreateEditMedicamentsModal
                showModal={showModal}
                showm={showm}
                editIndex={editIndex}
                formData={formData}
                setFormData={setFormData}
                handleAddOrEdit={handleAddOrEdit}
            />

            <Button variant="primary" onClick={addMedicaments}>
                Нов медикамент
            </Button>
        </main>
    );
}
