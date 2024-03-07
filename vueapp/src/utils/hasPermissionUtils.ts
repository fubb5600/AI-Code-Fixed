export const hasPermission = function (id: any, store: any): boolean {
    try {
        if (store.state.Auth == null) {
            return false;
        }
        if (id.includes(0)) {
            return true;
        } else {
            console.log('authUsed:' + store.state.Auth);
            return store.state.Auth.some((obj: any) => id.includes(obj));
        }
    } catch (error) {
        console.error(error);
        return false;
    } 
}

export default hasPermission;
