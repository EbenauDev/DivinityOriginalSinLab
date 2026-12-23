import axios from "axios";


export default class ClientHttp {
    constructor() {
        this.baseURL = "";
        this.instance = axios.create(
            {
                baseURL: this.baseURL,
                timeout: 15000,
                headers: { "Content-Type": "application/json" },
            }
        );
    }

    _normalizeError(error) {
        if (axios.isAxiosError(error)) {
            if (error.response) return error.response.data;

            return {
                message: error.message || "Erro de conexão. Tente novamente.",
                code: error.code,
            };
        }

        return { message: error?.message ?? "Erro inesperado." };
    }




    get(url, config = {}) {
        return new Promise((resolve, reject) => {
            this.instance
                .get(url, config)
                .then((response) => resolve(response.data))
                .catch((error) => reject(this._normalizeError(error)));
        });
    }


    post = (url, data = {}, config = {}) => {
        return new Promise((resolve, reject) => {
            this.instance
                .post(url, data, config)
                .then((response) => resolve(response.data))
                .catch((error) => reject(this._normalizeError(error)));
        });
    }

    put(url, data = {}, config = {}) {
        return new Promise((resolve, reject) => {
            this.instance
                .put(url, data, config)
                .then((response) => resolve(response.data))
                .catch((error) => reject(this._normalizeError(error)));
        });
    }


    patch(url, data = {}, config = {}) {
        return new Promise((resolve, reject) => {
            this.instance
                .patch(url, data, config)
                .then((response) => resolve(response.data))
                .catch((error) => reject(this._normalizeError(error)));
        });
    }


    del(url, config = {}) {
        return new Promise((resolve, reject) => {
            this.instance
                .delete(url, config)
                .then((response) => resolve(response.data))
                .catch((error) => reject(this._normalizeError(error)));
        });
    }

}
