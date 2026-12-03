import * as request from "../lib/request";

const baseUrl = "/Users";

export const getAll = async () => {
    return await request.get(baseUrl);
};

export const create = async (data) => {
    return await request.post(baseUrl, data);
};