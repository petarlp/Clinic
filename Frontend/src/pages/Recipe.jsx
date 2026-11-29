
import * as recipesService from "../services/recipesService";
import { dateFormatBg } from "../services/dateFormatBg";
import { useEffect, useState } from "react";

import * as medicamentsService from "../services/medicamentsService";
import * as doctorsService from "../services/doctorsService";
import * as patientsService from "../services/patientsService";

import CreateEditRecipeModal from "../components/CreateEditRecipeModal";
import PrintRecipeModal from "../components/PrintRecipeModal";

import Button from "react-bootstrap/Button";
import Swal from "sweetalert2";

export default function Recipe() {
    const [recipes, setRecipes] = useState([]);
    const [patients, setPatients] = useState([]);
    const [doctors, setDoctors] = useState([]);
    const [medicaments, setMedicaments] = useState([]);

    const [showModal, setShowModal] = useState(false);
    const [editIndex, setEditIndex] = useState(null);
    const [editId, setEditId] = useState(null);

    const [formData, setFormData] = useState({
        date: "",
        patientId: "",
        doctorId: "",
        medicamentId: "",
        exec: "",
        medText: "",
    });

    const [dataPrint, setDataPrint] = useState({});
    const [showModalRecipe, setShowModalRecipe] = useState(false);

    const showError = (err) => {
        console.error(err);

        Swal.fire({
            icon: "error",
            title: "Грешка",
            text: err?.message || err?.title || JSON.stringify(err),
        });
    };

    const loadRecipes = async () => {
        try {
            const result = await recipesService.getAll();
            setRecipes(result);
        } catch (err) {
            showError(err);
        }
    };

    useEffect(() => {
        const loadData = async () => {
            try {
                const [recipesData, patientsData, doctorsData, medicamentsData] =
                    await Promise.all([
                        recipesService.getAll(),
                        patientsService.getAll(),
                        doctorsService.getAll(),
                        medicamentsService.getAll(),
                    ]);

                setRecipes(recipesData);
                setPatients(patientsData);
                setDoctors(doctorsData);
                setMedicaments(medicamentsData);
            } catch (err) {
                showError(err);
            }
        };

        loadData();
    }, []);

    const showm = (value) => {
        setShowModal(value);
    };

    const showmPr = (value) => {
        setShowModalRecipe(value);
    };

    const resetForm = () => {
        setFormData({
            date: "",
            patientId: "",
            doctorId: "",
            medicamentId: "",
            exec: "",
            medText: "",
        });

        setEditIndex(null);
        setEditId(null);
    };

    const addRecipes = () => {
        resetForm();
        setShowModal(true);
    };

    const editRecord = (id, index) => {
        const selectedData = recipes[index];

        setFormData({
            date: selectedData.date ? new Date(selectedData.date) : "",
            patientId: String(selectedData.patientId),
            doctorId: String(selectedData.doctorId),
            medicamentId: String(selectedData.medicamentId),
            exec: selectedData.exec,
            medText: selectedData.medText,
        });

        setEditIndex(index);
        setEditId(id);
        setShowModal(true);
    };

    const formatDateForApi = (date) => {
        if (!date) return "";

        const d = date instanceof Date ? date : new Date(date);

        const year = d.getFullYear();
        const month = String(d.getMonth() + 1).padStart(2, "0");
        const day = String(d.getDate()).padStart(2, "0");

        return `${year}-${month}-${day}T00:00:00`;
    };

    const handleAddOrEdit = async () => {
        const requestData = {
            date: formatDateForApi(formData.date),
            patientId: Number(formData.patientId),
            doctorId: Number(formData.doctorId),
            medicamentId: Number(formData.medicamentId),
            exec: formData.exec,
            medText: formData.medText,
        };

        try {
            if (editId !== null) {
                await recipesService.update(editId, requestData);

                Swal.fire({
                    icon: "success",
                    title: "Успешно",
                    text: "Рецептата е редактирана.",
                });
            } else {
                await recipesService.create(requestData);

                Swal.fire({
                    icon: "success",
                    title: "Успешно",
                    text: "Рецептата е добавена.",
                });
            }

            await loadRecipes();
            resetForm();
            setShowModal(false);
        } catch (err) {
            showError(err);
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
            confirmButtonText: "Да, изтриване",
            cancelButtonText: "Отказ",
        }).then(async (result) => {
            if (result.isConfirmed) {
                try {
                    await recipesService.del(id);
                    await loadRecipes();

                    Swal.fire({
                        title: "Изтриване!",
                        text: "Избраният запис беше изтрит.",
                        icon: "success",
                    });
                } catch (err) {
                    showError(err);
                }
            }
        });
    };

    const showPrint = (recip) => {
        const patient = patients.find(p => p.id === recip.patientId);
        const doctor = doctors.find(d => d.id === recip.doctorId);
        const medicament = medicaments.find(m => m.id === recip.medicamentId);

        setDataPrint({
            ...recip,
            _patientId: patient || { name: recip.patientName },
            _doctorId: doctor || { name: recip.doctorName },
            _medicamentId: medicament || { name: recip.medicamentName },
            med_text: recip.medText,
        });

        setShowModalRecipe(true);
    };

    return (
        <main id="main" className="main">
            <div className="pagetitle">
                <h1>Рецепти</h1>
                <nav>
                    <ol className="breadcrumb">
                        <li className="breadcrumb-item">Начало</li>
                        <li className="breadcrumb-item active">
                            Издадени рецепти
                        </li>
                    </ol>
                </nav>
            </div>

            <section className="section recipes">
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
                                        <th>Отпускане</th>
                                        <th>Лекарство</th>
                                        <th>Прием</th>
                                        <th>Действия</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {recipes.map((recip, index) => (
                                        <tr key={recip.id}>
                                            <td>{index + 1}</td>
                                            <td>{dateFormatBg(recip.date)}</td>
                                            <td>{recip.patientName}</td>
                                            <td>{recip.doctorName}</td>
                                            <td>{recip.exec}</td>
                                            <td>{recip.medicamentName}</td>
                                            <td>{recip.medText}</td>
                                            <td>
                                                <i
                                                    className="bi bi-pencil-square edit_but"
                                                    onClick={() =>
                                                        editRecord(recip.id, index)
                                                    }
                                                />

                                                <i
                                                    className="bi bi-x-square del_but"
                                                    onClick={() =>
                                                        handleDelete(recip.id)
                                                    }
                                                />

                                                <i
                                                    className="bi bi-printer del_but"
                                                    onClick={() =>
                                                        showPrint(recip)
                                                    }
                                                />
                                            </td>
                                        </tr>
                                    ))}

                                    {recipes.length === 0 && (
                                        <tr>
                                            <td colSpan="8" className="text-center">
                                                Няма въведени рецепти.
                                            </td>
                                        </tr>
                                    )}
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </section>

            <CreateEditRecipeModal
                showModal={showModal}
                showm={showm}
                editIndex={editIndex}
                formData={formData}
                setFormData={setFormData}
                handleAddOrEdit={handleAddOrEdit}
                patients={patients}
                doctors={doctors}
                medicaments={medicaments}
            />

            <Button variant="primary" onClick={addRecipes}>
                Въведи рецепта
            </Button>

            <PrintRecipeModal
                showModalRecipe={showModalRecipe}
                showmPr={showmPr}
                dataPrint={dataPrint}
            />
        </main>
    );
}
