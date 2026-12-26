function initializeIndexedDB(collectionName) {
    let CURRENT_VERSION = 1;
    let DATABASE_NAME = "IFFramework";
    let blazorSchoolIndexedDb = indexedDB.open(DATABASE_NAME, CURRENT_VERSION);
    blazorSchoolIndexedDb.onupgradeneeded = function () {
        let db = blazorSchoolIndexedDb.result;
        db.createObjectStore(collectionName, { keyPath: "id" });
        //  db.createObjectStore(collectionName);
    }
}
function setIndexedDB(collectionName, value) {
    let CURRENT_VERSION = 1;
    let DATABASE_NAME = "IFFramework";
    let blazorSchoolIndexedDb = indexedDB.open(DATABASE_NAME, CURRENT_VERSION);

    blazorSchoolIndexedDb.onsuccess = function () {
        try {
            let db = blazorSchoolIndexedDb.result;

            // Überprüfen, ob die objectStore existiert
            if (!db.objectStoreNames.contains(collectionName)) {
                console.error(`ObjectStore "${collectionName}" does not exist.`);
                return;
            }
            // Ensure the object has the required key
            if (!value.id) {
                console.error("The object does not have an 'id' property.");
                return;
            }

            // Transaktion erstellen
            let transaction = db.transaction(collectionName, "readwrite");
            let collection = transaction.objectStore(collectionName);

            // Wert einfügen
            let request = collection.put(value);

            // Fehler-Callback
            request.onerror = function (event) {
                console.error(`Failed to write value to "${collectionName}":`, event.target.error);
            };


            transaction.onerror = function (event) {
                console.error("Transaction failed:", event.target.error);
            };
        } catch (error) {
            console.error("Error during IndexedDB operation:", error);
        }
    };

    blazorSchoolIndexedDb.onerror = function (event) {
        console.error("Failed to open IndexedDB:", event.target.error);
    };
}

/*
    Ermittelt die IndexedDB zur aktuellen Collection
*/
async function getIndexedDB(collectionName, id) {
    let CURRENT_VERSION = 1;
    let DATABASE_NAME = "IFFramework";
    let request = new Promise((resolve, reject) => {
        let dbOpen = indexedDB.open(DATABASE_NAME, CURRENT_VERSION);
        dbOpen.onupgradeneeded = function (event) {
            let db = event.target.result;
            // Erstelle das Object Store, falls es nicht existiert
            if (!db.objectStoreNames.contains(collectionName)) {
                db.createObjectStore(collectionName, { keyPath: "Id" });
            }
        };
        dbOpen.onsuccess = function () {
            let db = dbOpen.result;
            if (!db.objectStoreNames.contains(collectionName)) {
                reject(`Object store '${collectionName}' not found.`);
                return;
            }
            let transaction = db.transaction(collectionName, "readonly");
            let collection = transaction.objectStore(collectionName);
            let result = collection.get(id);

            result.onsuccess = function (e) {
                resolve(result.result);
            };
            result.onerror = function (e) {
                reject(e);
            };
        };
        dbOpen.onerror = function (e) {
            reject(e);
        };
    });

    let result = await request;
    return result;
}
async function deleteIndexedDB(collectionName, id) {
    let CURRENT_VERSION = 1;
    let DATABASE_NAME = "IFFramework";
    let request = new Promise((resolve) => {
        let blazorSchoolIndexedDb = indexedDB.open(DATABASE_NAME, CURRENT_VERSION);
        blazorSchoolIndexedDb.onsuccess = function () {
            let transaction = blazorSchoolIndexedDb.result.transaction(collectionName, "readwrite");
            let collection = transaction.objectStore(collectionName);
            let result = collection.delete(id);

            result.onsuccess = function (e) {
                resolve(result.result);
            }
            result.onerror = (event) => {
                console.error(`Fehler beim Löschen des Eintrags mit Schlüssel ${id}:`, event.target.errorCode);
            };
        }
    });

    let result = await request;

    return result;
}


async function getkeyIndexedDB(collectionName, id) {
    let CURRENT_VERSION = 1;
    let DATABASE_NAME = "IFFramework";
    let request = new Promise((resolve, reject) => {
        let blazorSchoolIndexedDb = indexedDB.open(DATABASE_NAME, CURRENT_VERSION);

        blazorSchoolIndexedDb.onsuccess = function () {
            try {
                let transaction = blazorSchoolIndexedDb.result.transaction(collectionName, "readonly");
                let collection = transaction.objectStore(collectionName);
                let result = collection.getKey(id);

                result.onsuccess = function () {
                    resolve(result.result);
                };

                result.onerror = function (event) {
                    console.error(`Error retrieving the key for ID ${id}:`, event.target.errorCode);
                    reject(new Error(`Failed to retrieve key for ID ${id}: ${event.target.errorCode}`));
                };
            } catch (error) {
                console.error("Transaction or object store error:", error);
                reject(error);
            }
        };

        blazorSchoolIndexedDb.onerror = function (event) {
            console.error("Failed to open IndexedDB:", event.target.errorCode);
            reject(new Error(`Failed to open IndexedDB: ${event.target.errorCode}`));
        };
    });

    return await request;
}

async function getAllKeysIndexedDB(collectionName) {
    return new Promise((resolve, reject) => {
        let blazorSchoolIndexedDb = indexedDB.open(DATABASE_NAME, CURRENT_VERSION);

        blazorSchoolIndexedDb.onsuccess = function () {
            try {
                let transaction = blazorSchoolIndexedDb.result.transaction(collectionName, "readonly");
                let collection = transaction.objectStore(collectionName);
                let request = collection.getAllKeys();

                request.onsuccess = function () {
                    resolve(request.result); // Gibt die Liste aller Keys zurück
                };

                request.onerror = function (event) {
                    console.error(`Error retrieving keys from collection ${collectionName}:`, event.target.errorCode);
                    reject(new Error(`Failed to retrieve keys from collection ${collectionName}: ${event.target.errorCode}`));
                };
            } catch (error) {
                console.error("Transaction or object store error:", error);
                reject(error);
            }
        };

        blazorSchoolIndexedDb.onerror = function (event) {
            console.error("Failed to open IndexedDB:", event.target.errorCode);
            reject(new Error(`Failed to open IndexedDB: ${event.target.errorCode}`));
        };
    });
}

/*
async function getIndexedDB(collectionName, id) {
    let CURRENT_VERSION = 1;
    let DATABASE_NAME = "IFFramework";
    let request = new Promise((resolve) => {
        let blazorSchoolIndexedDb = indexedDB.open(DATABASE_NAME, CURRENT_VERSION);
        blazorSchoolIndexedDb.onsuccess = function () {
            let transaction = blazorSchoolIndexedDb.result.transaction(collectionName, "readonly");
            let collection = transaction.objectStore(collectionName);
            let result = collection.get(id);

            result.onsuccess = function (e) {
                resolve(result.result);
            }
        }
    });

    let result = await request;

    return result;
}
*/