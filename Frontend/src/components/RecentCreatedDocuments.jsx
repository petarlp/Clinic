import { useEffect, useState } from "react";
import * as alistsService from "../services/alistsService";
import Swal from "sweetalert2";
import { dateFormatBg } from "../services/dateFormatBg";

export default function RecentSales() {
    const [alists, setAlists] = useState([]);

    useEffect(() => {
        alistsService.getAll()
            .then(result => {
                setAlists(result);
            })
            .catch(err => {
                console.log(err);
                Swal.fire({
                    icon: "error",
                    title: "Грешка",
                    text: err.message || "Грешка при зареждане на амбулаторните листи."
                });
            });
    }, []);

    // Показваме последните 5 амбулаторни листа
    const recentAlists = [...alists]
        .sort((a, b) => new Date(b.date) - new Date(a.date))
        .slice(0, 5);

    return (
        <div className="col-12">
            <div className="overflow-auto card recent-sales">
                <div className="card-body">
                    <h5 className="card-title">
                        Последно издадени амбулаторни листи
                    </h5>

                    <table className="table table-borderless datatable">
                        <thead>
                            <tr>
                                <th>#</th>
                                <th>Дата</th>
                                <th>Пациент</th>
                                <th>Лекар</th>
                            </tr>
                        </thead>

                        <tbody>
                            {recentAlists.map((al, index) => (
                                <tr key={al.id}>
                                    <td>{index + 1}</td>
                                    <td>{dateFormatBg(al.date)}</td>
                                    <td>{al.patientName}</td>
                                    <td>{al.doctorName}</td>
                                </tr>
                            ))}

                            {recentAlists.length === 0 && (
                                <tr>
                                    <td colSpan="4" className="text-center">
                                        Няма издадени амбулаторни листи.
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    );
}
