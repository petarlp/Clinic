
import * as mkbService from "../services/mkbService";
import { useEffect, useState } from "react";
import CreateEditMkbModal from "../components/CreateEditMkbModal";
import Button from "react-bootstrap/Button";
import Swal from "sweetalert2";

export default function Mkb() {
    const [mkb, setMkb] = useState([]);
    const [showModal, setShowModal] = useState(false);
    const [editIndex, setEditIndex] = useState(null);
    const [editId, setEditId] = useState(null);

    const [formData, setFormData] = useState({
        id: "",
        code: "",
        text: ""
    });

    useEffect(() => {
        loadMkb();
    }, []);

    const loadMkb = () => {
        mkbService.getAll()
            .then(result => setMkb(result))
            .catch(err => {
                console.log(err);
                Swal.fire({
                    icon: "error",
                    title: "Грешка",
                    text: err.message || "Грешка при зареждане на МКБ"
                });
            });
    };

    const showm = (val) => {
        setShowModal(val);
    };

    const addMkb = () => {
        setFormData({
            id: "",
            code: "",
            text: ""
        });

        setEditIndex(null);
        setEditId(null);
        setShowModal(true);
    };

    const editRecord = (id, index) => {
        const selectedData = mkb[index];

        setFormData({
            id: selectedData.id,
            code: selectedData.code,
            text: selectedData.text
        });

        setShowModal(true);
        setEditIndex(index);
        setEditId(id);
    };

    const handleAddOrEdit = async () => {
        try {
            if (editIndex !== null) {
                await mkbService.update(editId, {
                    code: formData.code,
                    text: formData.text
                });

                Swal.fire({
                    icon: "success",
                    title: "Успешно",
                    text: "Записът е редактиран."
                });
            } else {
                await mkbService.create({
                    code: formData.code,
                    text: formData.text
                });

                Swal.fire({
                    icon: "success",
                    title: "Успешно",
                    text: "Записът е добавен."
                });
            }

            await loadMkb();

            setFormData({ id: "", code: "", text: "" });
            setEditIndex(null);
            setEditId(null);
            setShowModal(false);
        } catch (err) {
            console.log(err);

            Swal.fire({
                icon: "error",
                title: "Грешка",
                text: err.message || "Възникна грешка при запис."
            });
        }
    };

    const handleDelete = (id, ind) => {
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
                    await mkbService.del(id);

                    const newData = [...mkb];
                    newData.splice(ind, 1);
                    setMkb(newData);

                    Swal.fire({
                        title: "Изтриване!",
                        text: "Избраният запис беше изтрит.",
                        icon: "success"
                    });
                } catch (err) {
                    console.log(err);

                    Swal.fire({
                        icon: "error",
                        title: "Грешка",
                        text: err.message || "Грешка при изтриване."
                    });
                }
            }
        });
    };

    return (
        <main id="main" className="main">

            <div className="pagetitle">
                <h1>Списък МКБ</h1>
                <nav>
                    <ol className="breadcrumb">
                        <li className="breadcrumb-item">
                            <a href="index.html">Начало</a>
                        </li>
                        <li className="breadcrumb-item active">
                            Списък МКБ
                        </li>
                    </ol>
                </nav>
            </div>

            <section className="section mkb">
                <div className="card">
                    <div className="card-body">
                        <div className="mt-3">
                            <table className="table table-striped table-hover w-100">
                                <thead>
                                    <tr>
                                        <th scope="col">#</th>
                                        <th scope="col">Код</th>
                                        <th scope="col">Наименование</th>
                                        <th scope="col">Действия</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {mkb.map((m, index) => (
                                        <tr key={m.id}>
                                            <td>{index + 1}</td>
                                            <td>{m.code}</td>
                                            <td>{m.text}</td>
                                            <td>
                                                <i
                                                    className="bi bi-pencil-square edit_but"
                                                    onClick={() => editRecord(m.id, index)}
                                                ></i>

                                                <i
                                                    className="bi bi-x-square del_but"
                                                    onClick={() => handleDelete(m.id, index)}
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

            <CreateEditMkbModal
                showModal={showModal}
                showm={showm}
                editIndex={editIndex}
                formData={formData}
                setFormData={setFormData}
                handleAddOrEdit={handleAddOrEdit}
            />

            <Button variant="primary" onClick={addMkb}>
                Нов МКБ
            </Button>

        </main>
    );
}
