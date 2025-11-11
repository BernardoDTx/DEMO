export enum Project {
    R2U = "r2u",
    NGS = "ngs",
}

export let roles: Record<string,Record<string,string[]>> = {}; 

export const setup = (project: Project): void => {
    switch (project) {
        case Project.R2U:
            roles = {
                "devices": {
                    "r2u-iotmanager": ["devices.read", "devices.update", "devices.delete", "devices.command"],
                }
            };
            break;
        case Project.NGS:
            roles = {
                "devices": {
                    "ngs-iotmanager": ["devices.read", "devices.write", "devices.remove", "devices.command"],
                },
                "aggregators": {
                    "iotmanager": ["aggregators.read", "aggregators.write", "aggregators.remove", "aggregators.command"],
                },
                "stations": {
                    "iotmanager": ["stations.read", "stations.write", "stations.remove", "stations.command"],
                },
                "vpps": {
                    "iotmanager": ["vpps.read", "vpps.write", "vpps.remove", "vpps.command"],
                }
            }
            break;
    }
}
